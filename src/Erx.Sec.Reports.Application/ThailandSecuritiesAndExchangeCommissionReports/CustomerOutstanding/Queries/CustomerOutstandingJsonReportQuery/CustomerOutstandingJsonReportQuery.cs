using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingJsonReportQuery
{
    public class CustomerOutstandingJsonReportQuery : IRequest<IEnumerable<CustomerOutstandingJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class CustomerOutstandingJsonReportQueryHandler : IRequestHandler<CustomerOutstandingJsonReportQuery, IEnumerable<CustomerOutstandingJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public CustomerOutstandingJsonReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<CustomerOutstandingJsonReportQueryResult>> Handle(CustomerOutstandingJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);
            var records = await _mediator.Send(new CustomerOutstandingReportQuery.CustomerOutstandingReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            var results = await _reportService.TransformAsync<CustomerOutstandingReportQueryResult, CustomerOutstandingJsonReportQueryResult>(records);
            return results;
        }
    }
}
