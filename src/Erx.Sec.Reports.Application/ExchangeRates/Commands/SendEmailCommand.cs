using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ExchangeRates.Commands
{
    public class SendEmailCommand : IRequest
    {
        public DateTime DateTime { get; set; }
    }

    internal class SendEmailCommandHandler : AsyncRequestHandler<SendEmailCommand>
    {
        private readonly ISecRepository<DailyExchangeRate> _repository;
        private readonly ISecConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger _logger;

        public SendEmailCommandHandler(
            ISecConfiguration configuration,
            ISecRepository<DailyExchangeRate> repository,
            IEmailService emailService,
            IDateTimeProvider dateTimeProvider,
            ILogger logger)
        {
            _configuration = configuration;
            _repository = repository;
            _emailService = emailService;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
        }

        protected override async Task Handle(SendEmailCommand request, CancellationToken cancellationToken)
        {
            var query = await _repository.QueryDefinitionAsync(
                q => q.Where(e => e.ThaiDate == request.DateTime.ToString("yyyyMMdd")),
                cancellationToken);
            var rates = query.ToList();
            var usdToThb = rates.FirstOrDefault(e => e.Id == "USDTHB");
            var emails = (await _configuration.GetExchangeRateEmailListAsync())
                .Select(e => e.Value)
                .ToArray();
            if (usdToThb is null)
            {
                _logger.Warning("USD Rate was not found");
                return;
            }

            _logger
                .ForContext("Emails", emails, true)
                .Information("Sending emails");

            var data = new
            {
                subject = "Exchange Rate",
                date = request.DateTime.ToString("yyyy-MM-dd"),
                generated = _dateTimeProvider.UtcNow.AddHours(7).ToString("yyyy-MM-dd HH:mm:ss.ffffff"),
                headers = new List<string> { "", "USD", "THB", "Market Cap." },
                fiats = rates
                    .Where(e => e.Symbol2 == "THB" && !e.IsFromInternal)
                    .Select(e => new
                    {
                        currency = e.Symbol1,
                        rate = e.Rate.ToString("N8")
                    })
                    .ToList(),
                crypto = rates
                    .Where(e => e.Symbol2 == "USD")
                    .Select(e => new
                    {
                        symbol = e.Symbol1,
                        fiats = new List<string> { e.Rate.ToString("N8"), (e.Rate * usdToThb.Rate).ToString("N8"), e.MarketCap is null ? "-" : e.MarketCap?.ToString("C") }
                    })
                    .ToList(),
                erx = rates
                    .Where(e => e.IsFromInternal && e.Symbol2 == "THB")
                    .Select(e => new
                    {
                        symbol = e.Symbol1,
                        rate = e.Rate.ToString("N8")
                    })
            };

            await _emailService.SendTemplateEmailAsync(
                "Exchange Rate",
                "noreply@er-x.io",
                "d-bf0298a32d3f4dfd8dc8426b0bfc8e5f",
                data,
                emails);
        }
    }
}
