using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.HistoricalRatesQuery
{
    public class HistoricalRatesQuery : IRequest<List<HistoricalRatesQueryResult>>
    {
        public string Token { get; set; }
        public string From { get; set; }
        public string To { get; set; }
    }

    internal class HistoricalRatesQueryHandler : IRequestHandler<HistoricalRatesQuery, List<HistoricalRatesQueryResult>>
    {
        private readonly IHistoricalRatesService _service;
        private readonly IDateTimeProvider _dateTimeProvider;

        public HistoricalRatesQueryHandler(
            IHistoricalRatesService service,
            IDateTimeProvider dateTimeProvider)
        {
            _service = service;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<HistoricalRatesQueryResult>> Handle(HistoricalRatesQuery request, CancellationToken cancellationToken)
        {
            var fromDate = _dateTimeProvider.Parse(request.From);
            var toDate = _dateTimeProvider.Parse(request.To);
            var rates = await _service.GetHistoricalRates(request.Token, fromDate, toDate);
            var results = from rate in rates
                          select new HistoricalRatesQueryResult
                          {
                              Date = rate.Date,
                              Rate = rate.Rate
                          };
            return results.OrderByDescending(e => e.Date).ToList();
        }
    }
}
