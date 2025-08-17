using System;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.TokenExchangeRateQuery
{
    public class TokenExchangeRateQueryResult
    {
        public string Id { get; set; }
        public string Symbol1 { get; set; }
        public string Symbol2 { get; set; }
        public decimal Rate { get; set; }
        public decimal? MarketCap { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}
