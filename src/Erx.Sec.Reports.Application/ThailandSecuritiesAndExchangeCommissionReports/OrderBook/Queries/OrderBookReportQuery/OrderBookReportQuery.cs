using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookReportQuery
{
    public class OrderBookReportQuery : IRequest<IEnumerable<OrderBookReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class OrderBookReportQueryHandler : IRequestHandler<OrderBookReportQuery, IEnumerable<OrderBookReportQueryResult>>
    {
        private readonly ISecRepository<Domain.Models.OrderBook> _secRepository;
        private readonly IMapper _mapper;

        public OrderBookReportQueryHandler(ISecRepository<Domain.Models.OrderBook> secRepository, IMapper mapper)
        {
            _secRepository = secRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderBookReportQueryResult>> Handle(OrderBookReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");

            Func<IOrderedQueryable<Domain.Models.OrderBook>, IQueryable<Domain.Models.OrderBook>> predicate =
                q => q.OrderByDescending(f => f.OrderDateTime).Where(f => f.SecReportDate == secReportDate);
            var reports = new List<OrderBookReportQueryResult>();
            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                reports.AddRange(items.Select(e => _mapper.Map<OrderBookReportQueryResult>(e)));
            }
            return reports;
        }
    }
}
