using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using System;

namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class TradeTransaction
    {
        [Format("yyyy-MM-dd HH:mm:ss")]
        public DateTime DateTime { get; set; }
        public string Pair { get; set; }
        public Side Side { get; set; }
        public int ContractNumber { get; set; }
        public decimal Quantity { get; set; }
        public string QuantityUnit { get; set; }
        public decimal Price { get; set; }
        public string PriceUnit { get; set; }
        public decimal Fee { get; set; }
        public string FeeUnit { get; set; }
        public decimal NetAmountAmount { get; set; }
        public string NetAmountUnit { get; set; }
    }
}
