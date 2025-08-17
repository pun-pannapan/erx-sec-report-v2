using System;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.InternalTokenExchangeRateQuery
{
    public class InternalTokenExchangeRateQueryResult
    {
        public string Symbol1 { get; set; }
        public string Symbol2 { get; set; }
        public decimal Rate { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string Id { get; set; }
        public bool IsFromInternal { get; set; }
    }
}
