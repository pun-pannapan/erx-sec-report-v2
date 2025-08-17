using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataJsonReportQuery
{
    public class CustomerDataJsonReportQuery : IRequest<IEnumerable<CustomerDataJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class CustomerDataJsonReportQueryHandler : IRequestHandler<CustomerDataJsonReportQuery, IEnumerable<CustomerDataJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public CustomerDataJsonReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<CustomerDataJsonReportQueryResult>> Handle(CustomerDataJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);
            var records = await _mediator.Send(new CustomerDataReportQuery.CustomerDataReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);
            var results = await _reportService.TransformAsync<CustomerDataReportQueryResult, CustomerDataJsonReportQueryResult>(records);
            return results;
        }
    }
}
