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

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataFileReportQuery
{
    public class CustomerDataFileReportQuery : IRequest<CustomerDataFileReportQueryResult>
    {
        public string DateTime { get; set; }
        public string Type { get; set; }
    }

    internal class CustomerDataFileReportQueryHandler : IRequestHandler<CustomerDataFileReportQuery, CustomerDataFileReportQueryResult>
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ISecService _secService;
        private readonly SecOptions _secOptions;
        private readonly IReportService _reportService;

        public CustomerDataFileReportQueryHandler(
            IMediator mediator,
            IMapper mapper,
            ISecService secService,
            IOptions<SecOptions> secOptions,
            IReportService reportService)
        {
            _mediator = mediator;
            _mapper = mapper;
            _secService = secService;
            _reportService = reportService;
            _secOptions = secOptions.Value;
        }

        public async Task<CustomerDataFileReportQueryResult> Handle(CustomerDataFileReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);

            var tmpRecords = await _mediator.Send(new CustomerDataReportQuery.CustomerDataReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);
            var records = _mapper.Map<List<CustomerDataJsonReportOverrideQueryResult>>(tmpRecords);
            var bytes = await _reportService.TransformAsync(records);

            if (!string.IsNullOrEmpty(request.Type) && request.Type.Equals("csv"))
            {
                return new CustomerDataFileReportQueryResult
                {
                    Bytes = bytes,
                    ContentType = "text/csv",
                    FileName = $"DA_CusData_{_secOptions.DbdNumber}_{datetime:yyyyMM}.csv"
                };
            }

            var date = new DateTime(datetime.Year, datetime.Month, 1);
            await using var ms = new MemoryStream(bytes);
            bytes = await _secService.EncryptAsync(date, ms, true);
            return new CustomerDataFileReportQueryResult
            {
                Bytes = bytes,
                ContentType = "application/octet-stream",
                FileName = $"DA_CusData_{_secOptions.DbdNumber}_{datetime:yyyyMM}.csv.gz.enc"
            };
        }
    }
}
