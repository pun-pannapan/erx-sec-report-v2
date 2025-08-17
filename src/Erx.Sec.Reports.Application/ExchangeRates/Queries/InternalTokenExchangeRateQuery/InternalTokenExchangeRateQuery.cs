using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.InternalTokenExchangeRateQuery
{
    public class InternalTokenExchangeRateQuery : IRequest<List<InternalTokenExchangeRateQueryResult>>
    {
        public string[] Tokens { get; set; }
        public DateTime ThaiDateTime { get; set; }
    }

    public class InternalTokenExchangeRateQueryHandler : IRequestHandler<InternalTokenExchangeRateQuery, List<InternalTokenExchangeRateQueryResult>>
    {
        private readonly IMySqlRepository _mySqlRepository;

        public InternalTokenExchangeRateQueryHandler(IMySqlRepository mySqlRepository)
        {
            _mySqlRepository = mySqlRepository;
        }

        public async Task<List<InternalTokenExchangeRateQueryResult>> Handle(InternalTokenExchangeRateQuery request, CancellationToken cancellationToken)
        {
            var instrumentQuery = await _mySqlRepository.GetInstrumentsAsync();
            var instruments = instrumentQuery
                .Where(e => !e.IsDisabled && e.Product2Symbol == "THB" && request.Tokens.Any(f => string.Equals(f, e.Product1Symbol, StringComparison.InvariantCultureIgnoreCase)))
                .ToList();

            var rates = new List<InternalTokenExchangeRateQueryResult>();
            var datetime = new DateTime(request.ThaiDateTime.Year, request.ThaiDateTime.Month, request.ThaiDateTime.Day, 17, 0, 0);
            foreach (var apexInstrument in instruments)
            {
                var rate = await _mySqlRepository.GetLatestTradePrice(apexInstrument.InstrumentId, datetime);
                rates.Add(new InternalTokenExchangeRateQueryResult
                {
                    Id = $"{apexInstrument.Product1Symbol}THB",
                    Symbol1 = apexInstrument.Product1Symbol,
                    Symbol2 = "THB",
                    CreatedDateTime = datetime,
                    Rate = rate?.Price ?? 0,
                    IsFromInternal = true
                });
            }
            return rates;
        }
    }
}
