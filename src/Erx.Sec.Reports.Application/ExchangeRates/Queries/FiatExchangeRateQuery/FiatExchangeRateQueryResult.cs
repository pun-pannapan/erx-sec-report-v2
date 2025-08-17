using System;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.FiatExchangeRateQuery
{
    public class FiatExchangeRateQueryResult
    {
        public string Symbol1 { get; set; }
        public string Symbol2 { get; set; }
        public decimal Rate { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string Id { get; set; }
    }
}
