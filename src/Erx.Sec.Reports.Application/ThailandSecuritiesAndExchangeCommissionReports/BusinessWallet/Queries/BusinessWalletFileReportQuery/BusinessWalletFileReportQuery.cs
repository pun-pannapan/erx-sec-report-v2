using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletFileReportQuery
{
    public class BusinessWalletFileReportQuery : IRequest<BusinessWalletFileReportQueryResult>
    {
        public string DateTime { get; set; }
        public string Type { get; set; }
    }

    internal class BusinessWalletFileReportQueryHandler : IRequestHandler<BusinessWalletFileReportQuery, BusinessWalletFileReportQueryResult>
    {
        private readonly IMediator _mediator;
        private readonly SecOptions _secOptions;
        private readonly IMapper _mapper;
        private readonly ISecService _secService;
        private readonly IReportService _reportService;

        public BusinessWalletFileReportQueryHandler(IMediator mediator, IOptions<SecOptions> secOptions, IMapper mapper, ISecService secService, IReportService reportService)
        {
            _mediator = mediator;
            _mapper = mapper;
            _secService = secService;
            _reportService = reportService;
            _secOptions = secOptions.Value;
        }

        public async Task<BusinessWalletFileReportQueryResult> Handle(BusinessWalletFileReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);
            var tmpRecords = await _mediator.Send(new BusinessWalletsReportQuery.BusinessWalletsReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);
            var records = _mapper.Map<List<BusinessWalletsReportOverrideQueryResult>>(tmpRecords);
            var bytes = await _reportService.TransformAsync(records);

            if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("csv"))
            {
                return new BusinessWalletFileReportQueryResult
                {
                    Bytes = bytes,
                    ContentType = "text/csv",
                    FileName = $"DA_BusWallet_{_secOptions.DbdNumber}_{datetime:yyyyMM}.csv"
                };
            }

            var date = new DateTime(datetime.Year, datetime.Month, 1);
            await using var ms = new MemoryStream(bytes);
            bytes = await _secService.EncryptAsync(date, ms, true);
            return new BusinessWalletFileReportQueryResult
            {
                Bytes = bytes,
                ContentType = "application/octet-stream",
                FileName = $"DA_BusWallet_{_secOptions.DbdNumber}_{datetime:yyyyMM}.csv.gz.enc"
            };
        }
    }
}
