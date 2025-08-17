using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookReportQuery
{
    public class TradeBookReportQuery : IRequest<IEnumerable<TradeBookReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class TradeBookReportQueryHandler : IRequestHandler<TradeBookReportQuery, IEnumerable<TradeBookReportQueryResult>>
    {
        private readonly ISecRepository<Domain.Models.TradeBook> _secRepository;
        private readonly IMapper _mapper;

        public TradeBookReportQueryHandler(ISecRepository<Domain.Models.TradeBook> secRepository, IMapper mapper)
        {
            _secRepository = secRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TradeBookReportQueryResult>> Handle(TradeBookReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");

            Func<IOrderedQueryable<Domain.Models.TradeBook>, IQueryable<Domain.Models.TradeBook>> predicate =
                q => q.Where(f => f.SecReportDate == secReportDate);
            var reports = new List<TradeBookReportQueryResult>();
            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                reports.AddRange(items.Select(e => _mapper.Map<TradeBookReportQueryResult>(e)));
            }
            return reports;
        }
    }
}
