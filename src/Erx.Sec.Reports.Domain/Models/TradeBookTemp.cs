using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;

namespace Erx.Sec.Reports.Domain.Models
{
    public class TradeBookTemp
    {
        public OrderBook BuyOrderBook { get; set; }
        public OrderTrade BuyOrderTrade { get; set; }
        public OrderBook SellOrderBook { get; set; }
        public OrderTrade SellOrderTrade { get; set; }
    }
}
