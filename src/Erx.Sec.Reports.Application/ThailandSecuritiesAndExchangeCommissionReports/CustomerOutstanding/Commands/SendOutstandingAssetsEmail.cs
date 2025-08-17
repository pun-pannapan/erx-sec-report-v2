using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands
{
    public class SendOutstandingAssetsEmail : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class SendOutstandingAssetsEmailHandler : IRequestHandler<SendOutstandingAssetsEmail, bool>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IEmailService _emailService;
        private readonly ISecConfiguration _secConfiguration;
        private readonly IMediator _mediator;
        private readonly OutstandingReportOptions _outstandingReportOptions;

        public SendOutstandingAssetsEmailHandler(
            IExchangeRepository<Investor> investorRepository,
            IDateTimeProvider dateTimeProvider,
            IEmailService emailService,
            ISecConfiguration secConfiguration,
            IOptions<OutstandingReportOptions> outstandingReportOptions,
            IMediator mediator)
        {
            _investorRepository = investorRepository;
            _dateTimeProvider = dateTimeProvider;
            _emailService = emailService;
            _secConfiguration = secConfiguration;
            _mediator = mediator;
            _outstandingReportOptions = outstandingReportOptions.Value;
        }

        public async Task<bool> Handle(SendOutstandingAssetsEmail request, CancellationToken cancellationToken)
        {
            if (!_outstandingReportOptions.IsSendOutstandingAssetsEmail) return false;
            var d = _dateTimeProvider.Parse(request.DateTime);
            var datetime = new DateTime(d.Year, d.Month, 1).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
            var success = 0;
            var failed = new List<dynamic>();
            void CreateFailedRecord(string id, string reason) => failed.Add(new { OktaId = id, Reason = reason });

            await foreach (var investors in _investorRepository.QueryDefinitionAsyncEnumerable(cancellationToken: cancellationToken))
            {
                foreach (var investor in investors)
                {
                    try
                    {
                        var pdf = await _mediator.Send(new GeneratePdfOutstandingReportCommand.GeneratePdfOutstandingReportCommand
                        {
                            DateTime = datetime,
                            InvestorId = investor.Id
                        }, cancellationToken);

                        var isSuccess = await _emailService.SendMonthlyOutstandingAssetsAsync(pdf.Email, datetime, pdf.Stream);
                        if (!isSuccess) continue;
                        success++;
                    }
                    catch (Exception e)
                    {
                        CreateFailedRecord(investor.OktaId, e.Message);
                    }
                }
            }

            var resultEmails = await _secConfiguration.GetDailyTradeConfirmationResultListAsync();
            var sb = new StringBuilder("Monthly Outstanding Asset Result:<br>");
            var total = success + failed.Count;
            sb.Append($"Success: {success}<br>");
            sb.Append($"Failed:{failed.Count}<br>");
            sb.Append($"Total: {total}<br><br>");

            foreach (var x in failed)
            {
                sb.Append($"OktaId: {x.OktaId}, Reason: {x.Reason}<br>");
            }

            var content = sb.ToString();
            foreach (var configuration in resultEmails)
            {
                await _emailService.SendEmailAsync("Monthly Outstanding Asset email result", content, configuration.Value);
            }

            return true;
        }
    }
}
