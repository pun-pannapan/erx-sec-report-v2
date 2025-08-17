using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using CsvHelper;
using CsvHelper.Configuration;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawFileReportQuery;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using Microsoft.Extensions.Options;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class GenerateDepositTransferWithdrawReportCommand : IRequest
    {
        public string DateTime { get; set; }
        public bool IsOverwrite { get; set; }
    }

    internal class GenerateDepositTransferWithdrawReportCommandHandler : AsyncRequestHandler<GenerateDepositTransferWithdrawReportCommand>
    {
        private readonly ISecRepository<DtwReport> _secRepository;
        private readonly ISecRepository<Report> _secReportRepository;
        private readonly IMapper _mapper;
        private readonly IBlobService _blobService;
        private readonly SecOptions _secOptions;
        private readonly ReportOptions _reportOptions;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GenerateDepositTransferWithdrawReportCommandHandler(
            ISecRepository<DtwReport> secRepository,
            IMapper mapper,
            IBlobService blobService,
            ISecRepository<Report> secReportRepository,
            IOptions<SecOptions> secOptions,
            IDateTimeProvider dateTimeProvider,
            IOptions<ReportOptions> reportOptions)
        {
            _secRepository = secRepository;
            _mapper = mapper;
            _blobService = blobService;
            _secReportRepository = secReportRepository;
            _dateTimeProvider = dateTimeProvider;
            _reportOptions = reportOptions.Value;
            _secOptions = secOptions.Value;
        }

        protected override async Task Handle(GenerateDepositTransferWithdrawReportCommand request, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            var createdDateTime = _dateTimeProvider.UtcNow;
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");
            var report = await _secReportRepository.GetEntityByIdAsync("depositTransferWithdraw", request.DateTime);
            if (report is not null && !request.IsOverwrite)
            {
                return;
            }

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                Encoding = Encoding.UTF8,
                IgnoreReferences = true
            };

            var fileName = $"DA_DTWreport_{_secOptions.DbdNumber}_{_secOptions.LicenseNumber}_{datetime:yyyyMMdd}.csv";
            await using var csvStream = await _blobService.CreateBlobAsync(_reportOptions.ContainerName, fileName, cancellationToken);
            await using var stream = new StreamWriter(csvStream);
            await using var csvWriter = new CsvWriter(stream, config);

            var counter = 0;
            Func<IOrderedQueryable<DtwReport>, IQueryable<DtwReport>> predicate =
                q => q.Where(f => f.SecReportDate == secReportDate);

            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                var results = items.Select(e => _mapper.Map<DepositTransferWithdrawReportOverrideQueryResult>(e)).ToList();
                counter += results.Count;

                await csvWriter.WriteRecordsAsync(results, cancellationToken);
                await csvWriter.FlushAsync();
                await stream.FlushAsync();
            }

            stopwatch.Stop();
            if (report is null)
            {
                await _secReportRepository.CreateEntityAsync(new Report
                {
                    CreatedDateTime = createdDateTime,
                    Elapsed = stopwatch.Elapsed,
                    Id = "depositTransferWithdraw",
                    SecReportDate = request.DateTime,
                    TotalRecords = counter,
                    FileName = fileName
                });
                return;
            }

            report.CreatedDateTime = createdDateTime;
            report.Elapsed = stopwatch.Elapsed;
            report.TotalRecords = counter;
            await _secReportRepository.UpdateEntityAsync(report);
        }
    }
}
