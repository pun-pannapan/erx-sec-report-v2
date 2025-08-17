using CsvHelper;
using CsvHelper.Configuration;
using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.CreateDailyCustomerOutstandingReportCommand
{
    public class CreateDailyCustomerOutstandingReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class CreateDailyCustomerOutstandingReportCommandHandler : AsyncRequestHandler<CreateDailyCustomerOutstandingReportCommand>
    {
        private readonly ISecConfiguration _configuration;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IExchangeRepository<Investor> _repository;
        private readonly ILogger _logger;
        private readonly IBlobService _blobService;
        private readonly IEmailService _emailService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateDailyCustomerOutstandingReportCommandHandler(
            ISecConfiguration configuration,
            IMySqlRepository mySqlRepository,
            IExchangeRepository<Investor> repository,
            ILogger logger,
            IBlobService blobService,
            IEmailService emailService,
            IDateTimeProvider dateTimeProvider)
        {
            _configuration = configuration;
            _mySqlRepository = mySqlRepository;
            _repository = repository;
            _logger = logger;
            _blobService = blobService;
            _emailService = emailService;
            _dateTimeProvider = dateTimeProvider;
        }

        protected override async Task Handle(CreateDailyCustomerOutstandingReportCommand request, CancellationToken cancellationToken)
        {
            var emails = (await _configuration.GetDailyOutstandingEmailListAsync())
                .Select(e => e.Value)
                .ToArray();
            if (!emails.Any())
            {
                _logger.Warning("No email was found");
                return;
            }

            var datetime = _dateTimeProvider.Parse(request.DateTime).AddDays(1).AddHours(-7);
            var positions = await GetInvestorPositionsAsync(datetime, cancellationToken);
            var csvBytes = await ExportCsvFileBytesAsync(positions);
            var currentDateTime = _dateTimeProvider.ThaiTime;
            var fileName = $"ApexOutstanding_{currentDateTime.AddDays(-1):yyyyMMddHHmmss}.csv";
            await _blobService.UploadAsync(new UploadFileRequest
            {
                Content = new MemoryStream(csvBytes),
                Filename = fileName
            }, isOverWrite: true);

            await _emailService.SendTemplateEmailAsync(
                "Outstanding Report",
                "noreply@er-x.io",
                "d-ec81a36c0df34fa482e95b1b4122b488",
                new
                {
                    fileName,
                    generated = currentDateTime.ToString("yyyy-MM-dd HH:mm:ss.ffffff")
                },
                emails);
        }

        private async Task<List<AccountPosition>> GetInvestorPositionsAsync(DateTime utcDateTime, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            var positions = await _mySqlRepository.GetAccountPositionsAsync(utcDateTime);
            if (!positions.Any()) return default;
            var accountNames = positions.Select(e => e.AccountName).ToHashSet();
            var investors = (await _repository.QueryDefinitionAsync(e => e.Where(f => accountNames.Contains(f.OktaId)), cancellationToken))
                .ToDictionary(k => k.OktaId, v => new
                {
                    InvestorId = v.Id,
                    Email = v.EmailAddresses?.FirstOrDefault(e => e.IsPrimary)?.Address ??
                            v.EmailAddresses?.FirstOrDefault()?.Address ??
                            "N/A"
                });

            var accountPositions = (
                from p in positions
                let i = investors.TryGetValue(p.AccountName, out var i) ? i : default
                where investors.ContainsKey(p.AccountName)
                select new AccountPosition
                {
                    AccountId = p.AccountId,
                    Amount = p.Amount,
                    ProductSymbol = p.Symbol,
                    InvestorId = i.InvestorId,
                    Email = i.Email
                }).ToList();

            _logger.Information("Total outstanding {Outstanding} - {Elapsed}", accountPositions.Count, stopwatch.Elapsed);
            return accountPositions;
        }

        private static async Task<byte[]> ExportCsvFileBytesAsync(IEnumerable<AccountPosition> models)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                Encoding = Encoding.UTF8,
                IgnoreReferences = true
            };
            await using var memoryStream = new MemoryStream();
            await using var stream = new StreamWriter(memoryStream);
            await using var csv = new CsvWriter(stream, config);
            await csv.WriteRecordsAsync(models).ConfigureAwait(false);
            await csv.FlushAsync().ConfigureAwait(false);
            await stream.FlushAsync().ConfigureAwait(false);
            return memoryStream.ToArray();
        }

        private record AccountPosition
        {
            public string InvestorId { get; set; }
            public string Email { get; set; }
            public int AccountId { get; set; }
            public string ProductSymbol { get; set; }
            public decimal Amount { get; set; }
        }

        private record InvestorInfo
        {
            public string InvestorId { get; set; }
            public string Email { get; set; }
        }
    }
}
