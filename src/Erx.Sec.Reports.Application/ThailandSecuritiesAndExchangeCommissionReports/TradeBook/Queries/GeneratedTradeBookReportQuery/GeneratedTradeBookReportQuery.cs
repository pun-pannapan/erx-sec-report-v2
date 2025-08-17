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

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GeneratedTradeBookReportQuery
{
    public class GeneratedTradeBookReportQuery : IRequest<GeneratedTradeBookReportQueryResult>
    {
        public string DateTime { get; set; }
        public string Type { get; set; }
    }

    internal class GeneratedTradeBookReportQueryQueryHandler : IRequestHandler<GeneratedTradeBookReportQuery, GeneratedTradeBookReportQueryResult>
    {
        private readonly ReportOptions _reportOptions;
        private readonly IBlobService _blobService;
        private readonly ISecRepository<Report> _reportRepository;
        private readonly ISecService _secService;

        public GeneratedTradeBookReportQueryQueryHandler(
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

        public async Task<GeneratedTradeBookReportQueryResult> Handle(GeneratedTradeBookReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var report = await _reportRepository.GetEntityByIdAsync("tradeBook", request.DateTime);
            if (report is null) return default;
            var bytes = await _blobService.GetBlobAsync(_reportOptions.ContainerName, report.FileName);

            if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("csv"))
            {
                return new GeneratedTradeBookReportQueryResult
                {
                    Bytes = bytes,
                    ContentType = "text/csv",
                    FileName = report.FileName
                };
            }

            await using var ms = new MemoryStream(bytes);
            bytes = await _secService.EncryptAsync(datetime, ms, false);
            return new GeneratedTradeBookReportQueryResult
            {
                Bytes = bytes,
                ContentType = "application/octet-stream",
                FileName = $"{report.FileName}.gz.enc"
            };
        }
    }
}
