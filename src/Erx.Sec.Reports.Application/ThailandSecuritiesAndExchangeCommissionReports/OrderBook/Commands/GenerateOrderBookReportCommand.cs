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
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookFileReportQuery;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using Microsoft.Extensions.Options;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class GenerateOrderBookReportCommand : IRequest
    {
        public string DateTime { get; set; }
        public bool IsOverwrite { get; set; }
    }

    internal class GenerateOrderBookReportsCommandHandler : AsyncRequestHandler<GenerateOrderBookReportCommand>
    {
        private readonly ISecRepository<Domain.Models.OrderBook> _secRepository;
        private readonly ISecRepository<Report> _secReportRepository;
        private readonly IMapper _mapper;
        private readonly IBlobService _blobService;
        private readonly SecOptions _secOptions;
        private readonly ReportOptions _reportOptions;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GenerateOrderBookReportsCommandHandler(
            ISecRepository<Domain.Models.OrderBook> secRepository,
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

        protected override async Task Handle(GenerateOrderBookReportCommand request, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");
            var report = await _secReportRepository.GetEntityByIdAsync("orderBook", request.DateTime);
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

            var fileName = $"DA_Orderbook_{_secOptions.DbdNumber}_{_secOptions.LicenseNumber}_{datetime:yyyyMMdd}.csv";
            await using var csvStream = await _blobService.CreateBlobAsync(_reportOptions.ContainerName, fileName, cancellationToken);
            await using var stream = new StreamWriter(csvStream);
            await using var csvWriter = new CsvWriter(stream, config);

            var counter = 0;
            Func<IOrderedQueryable<Domain.Models.OrderBook>, IQueryable<Domain.Models.OrderBook>> predicate =
                q => q.OrderByDescending(f => f.OrderDateTime).Where(f => f.SecReportDate == secReportDate);

            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                var results = items
                    .OrderBy(e => e.OrderDateTime)
                    .ThenBy(e => e.OrderStatus)
                    .Select(e => _mapper.Map<OrderBookReportOverrideQueryResult>(e)).ToList();
                counter += results.Count;

                await csvWriter.WriteRecordsAsync(results, cancellationToken);
                await csvWriter.FlushAsync();
                await stream.FlushAsync();
            }

            stopwatch.Stop();
            var createdDateTime = _dateTimeProvider.UtcNow;
            if (report is null)
            {
                await _secReportRepository.CreateEntityAsync(new Report
                {
                    CreatedDateTime = createdDateTime,
                    Elapsed = stopwatch.Elapsed,
                    Id = "orderBook",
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
