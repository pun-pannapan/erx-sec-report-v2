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

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GeneratedCustomerOutstandingReportQuery
{
    public class GeneratedCustomerOutstandingReportQuery : IRequest<GeneratedCustomerOutstandingReportQueryResult>
    {
        public string DateTime { get; set; }
        public string Type { get; set; }
    }

    internal class GeneratedCustomerWalletsReportQueryHandler : IRequestHandler<GeneratedCustomerOutstandingReportQuery, GeneratedCustomerOutstandingReportQueryResult>
    {
        private readonly ReportOptions _reportOptions;
        private readonly IBlobService _blobService;
        private readonly ISecRepository<Report> _reportRepository;
        private readonly ISecService _secService;

        public GeneratedCustomerWalletsReportQueryHandler(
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

        public async Task<GeneratedCustomerOutstandingReportQueryResult> Handle(GeneratedCustomerOutstandingReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);
            var report = await _reportRepository.GetEntityByIdAsync("customerOutstanding", datetime.ToString("yyyy-MM-dd"));
            if (report is null) return default;
            var bytes = await _blobService.GetBlobAsync(_reportOptions.ContainerName, report.FileName);

            if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("csv"))
            {
                return new GeneratedCustomerOutstandingReportQueryResult
                {
                    Bytes = bytes,
                    ContentType = "text/csv",
                    FileName = report.FileName
                };
            }

            var date = new DateTime(datetime.Year, datetime.Month, 1);
            await using var ms = new MemoryStream(bytes);
            bytes = await _secService.EncryptAsync(date, ms, true);
            return new GeneratedCustomerOutstandingReportQueryResult
            {
                Bytes = bytes,
                ContentType = "application/octet-stream",
                FileName = $"{report.FileName}.gz.enc"
            };
        }
    }
}
