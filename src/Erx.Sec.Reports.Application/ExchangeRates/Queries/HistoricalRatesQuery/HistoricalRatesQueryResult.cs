using System;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.HistoricalRatesQuery
{
    public class HistoricalRatesQueryResult
    {
        public DateTime Date { get; set; }
        public decimal Rate { get; set; }
    }
}
