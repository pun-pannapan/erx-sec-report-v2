using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationJsonReportQuery
{
    public class IdentificationJsonReportQuery : IRequest<IEnumerable<IdentificationJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class IdentificationJsonReportQueryHandler : IRequestHandler<IdentificationJsonReportQuery, IEnumerable<IdentificationJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public IdentificationJsonReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<IdentificationJsonReportQueryResult>> Handle(IdentificationJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            datetime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1).AddDays(-1);
            var records = await _mediator.Send(new IdentificationReportQuery.IdentificationReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            var results = await _reportService.TransformAsync<IdentificationReportQueryResult, IdentificationJsonReportQueryResult>(records);
            return results;
        }
    }
}
