using Erx.Sec.Reports.Domain.Attributes;
using System;

namespace Erx.Sec.Reports.Domain.Models
{
    public class DailyExchangeRate : IBaseModel
    {
        public string Symbol1 { get; set; }
        public string Symbol2 { get; set; }
        public decimal Rate { get; set; }
        public decimal? MarketCap { get; set; }
        public bool IsFromInternal { get; set; }
        [PartitionKey]
        public string ThaiDate { get; set; }

        public DateTime CreatedDateTime { get; set; }
        public string Id { get; set; }
    }
}
