using System;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.ExchangeRate
{
    public class HistoricalRate
    {
        public DateTime Date { get; set; }
        public decimal Rate { get; set; }
    }
}
