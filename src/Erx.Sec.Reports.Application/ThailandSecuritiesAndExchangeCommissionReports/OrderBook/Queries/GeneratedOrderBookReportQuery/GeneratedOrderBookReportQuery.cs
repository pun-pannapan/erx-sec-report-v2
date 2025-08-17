using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.GeneratedOrderBookReportQuery
{
    public class GeneratedOrderBookReportQuery : IRequest<GeneratedOrderBookReportQueryResult>
    {
        public string DateTime { get; set; }
        public string Type { get; set; }
    }

    internal class GeneratedOrderBookReportQueryHandler : IRequestHandler<GeneratedOrderBookReportQuery, GeneratedOrderBookReportQueryResult>
    {
        private readonly ReportOptions _reportOptions;
        private readonly IBlobService _blobService;
        private readonly ISecRepository<Report> _reportRepository;
        private readonly ISecService _secService;

        public GeneratedOrderBookReportQueryHandler(
            IBlobService blobService,
            ISecRepository<Report> reportRepository,
            IOptions<ReportOptions> reportOptions,
            ISecService secService)
        {
            _blobService = blobService;
            _reportRepository = reportRepository;
            _secService = secService;
            _reportOptions = reportOptions.Value;
        }

        public async Task<GeneratedOrderBookReportQueryResult> Handle(GeneratedOrderBookReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var report = await _reportRepository.GetEntityByIdAsync("orderBook", request.DateTime);
            if (report is null) return default;
            var bytes = await _blobService.GetBlobAsync(_reportOptions.ContainerName, report.FileName);

            if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("csv"))
            {
                return new GeneratedOrderBookReportQueryResult
                {
                    Bytes = bytes,
                    ContentType = "text/csv",
                    FileName = report.FileName
                };
            }

            await using var ms = new MemoryStream(bytes);
            bytes = await _secService.EncryptAsync(datetime, ms, false);
            return new GeneratedOrderBookReportQueryResult
            {
                Bytes = bytes,
                ContentType = "application/octet-stream",
                FileName = $"{report.FileName}.gz.enc"
            };
        }
    }
}
