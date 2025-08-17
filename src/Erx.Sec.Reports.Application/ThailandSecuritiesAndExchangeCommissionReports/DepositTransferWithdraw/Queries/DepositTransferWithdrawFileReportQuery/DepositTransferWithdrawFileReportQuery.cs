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

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawFileReportQuery
{
    public class DepositTransferWithdrawFileReportQuery : IRequest<DepositTransferWithdrawFileReportQueryResult>
    {
        public string DateTime { get; set; }
        public string Type { get; set; }
    }

    internal class DepositTransferWithdrawFileReportQueryHandler : IRequestHandler<DepositTransferWithdrawFileReportQuery, DepositTransferWithdrawFileReportQueryResult>
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ISecService _secService;
        private readonly SecOptions _secOptions;
        private readonly IReportService _reportService;

        public DepositTransferWithdrawFileReportQueryHandler(
            IMediator mediator,
            IMapper mapper,
            ISecService secService,
            IOptions<SecOptions> secOptions,
            IReportService reportService)
        {
            _mediator = mediator;
            _mapper = mapper;
            _secService = secService;
            _secOptions = secOptions.Value;
            _reportService = reportService;
        }

        public async Task<DepositTransferWithdrawFileReportQueryResult> Handle(DepositTransferWithdrawFileReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var tmpRecords = await _mediator.Send(new DepositTransferWithdrawReportQuery.DepositTransferWithdrawReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            var records = _mapper.Map<List<DepositTransferWithdrawReportOverrideQueryResult>>(tmpRecords);
            var bytes = await _reportService.TransformAsync(records);

            if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("csv"))
            {
                return new DepositTransferWithdrawFileReportQueryResult
                {
                    Bytes = bytes,
                    ContentType = "text/csv",
                    FileName = $"DA_DTWreport_{_secOptions.DbdNumber}_{_secOptions.LicenseNumber}_{datetime:yyyyMMdd}.csv"
                };
            }

            await using var ms = new MemoryStream(bytes);
            bytes = await _secService.EncryptAsync(datetime, ms, false);
            return new DepositTransferWithdrawFileReportQueryResult
            {
                Bytes = bytes,
                ContentType = "application/octet-stream",
                FileName = $"DA_DTWreport_{_secOptions.DbdNumber}_{_secOptions.LicenseNumber}_{datetime:yyyyMMdd}.csv.gz.enc"
            };
        }
    }
}
