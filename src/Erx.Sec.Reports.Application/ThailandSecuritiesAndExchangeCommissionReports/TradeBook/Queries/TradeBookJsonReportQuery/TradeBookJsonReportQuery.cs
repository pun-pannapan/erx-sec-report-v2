using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookJsonReportQuery
{
    public class TradeBookJsonReportQuery : IRequest<IEnumerable<TradeBookJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class TradeBookJsonReportQueryHandler : IRequestHandler<TradeBookJsonReportQuery, IEnumerable<TradeBookJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public TradeBookJsonReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<TradeBookJsonReportQueryResult>> Handle(TradeBookJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var records = await _mediator.Send(new TradeBookReportQuery.TradeBookReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            var results = await _reportService.TransformAsync<TradeBookReportQueryResult, TradeBookJsonReportQueryResult>(records);
            return results;
        }
    }
}
