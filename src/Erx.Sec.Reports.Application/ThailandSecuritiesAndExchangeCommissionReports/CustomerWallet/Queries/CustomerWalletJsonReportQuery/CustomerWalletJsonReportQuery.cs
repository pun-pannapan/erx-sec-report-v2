using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletJsonReportQuery
{
    public class CustomerWalletJsonReportQuery : IRequest<IEnumerable<CustomerWalletJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class CustomerWalletJsonReportQueryHandler : IRequestHandler<CustomerWalletJsonReportQuery, IEnumerable<CustomerWalletJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public CustomerWalletJsonReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<CustomerWalletJsonReportQueryResult>> Handle(CustomerWalletJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);
            var records = await _mediator.Send(new CustomerWalletReportQuery.CustomerWalletReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            var results = await _reportService.TransformAsync<CustomerWalletReportQueryResult, CustomerWalletJsonReportQueryResult>(records);
            return results;
        }
    }
}
