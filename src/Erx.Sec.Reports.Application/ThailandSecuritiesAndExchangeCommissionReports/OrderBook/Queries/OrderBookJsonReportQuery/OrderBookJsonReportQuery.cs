using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookJsonReportQuery
{
    public class OrderBookJsonReportQuery : IRequest<IEnumerable<OrderBookJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class OrderBookJsonReportQueryHandler : IRequestHandler<OrderBookJsonReportQuery, IEnumerable<OrderBookJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public OrderBookJsonReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<OrderBookJsonReportQueryResult>> Handle(OrderBookJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var records = await _mediator.Send(new OrderBookReportQuery.OrderBookReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            var results = await _reportService.TransformAsync<OrderBookReportQueryResult, OrderBookJsonReportQueryResult>(records);
            return results;
        }
    }
}
