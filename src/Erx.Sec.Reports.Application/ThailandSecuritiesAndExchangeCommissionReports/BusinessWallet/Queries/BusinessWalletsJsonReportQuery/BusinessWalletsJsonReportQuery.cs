using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletsReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletsJsonReportQuery
{
    public class BusinessWalletsJsonReportQuery : IRequest<IEnumerable<BusinessWalletsJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class BusinessWalletsSecReportQueryHandler : IRequestHandler<BusinessWalletsJsonReportQuery, IEnumerable<BusinessWalletsJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public BusinessWalletsSecReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<BusinessWalletsJsonReportQueryResult>> Handle(BusinessWalletsJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);
            var records = await _mediator.Send(new BusinessWalletsReportQuery.BusinessWalletsReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);
            var results = await _reportService.TransformAsync<BusinessWalletsReportQueryResult, BusinessWalletsJsonReportQueryResult>(records);
            return results;
        }
    }
}
