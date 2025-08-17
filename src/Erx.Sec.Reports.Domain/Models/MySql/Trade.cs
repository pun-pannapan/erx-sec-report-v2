using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using System;

namespace Erx.Sec.Reports.Domain.Models.MySql
{
    public class Trade
    {
        public int TradeId { get; set; }
        public int AccountId { get; set; }
        public int CounterPartyAccountId { get; set; }
        public int InstrumentId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Value { get; set; }
        public Side Side { get; set; }
        public DateTime TradeDateTime { get; set; }
    }
}
