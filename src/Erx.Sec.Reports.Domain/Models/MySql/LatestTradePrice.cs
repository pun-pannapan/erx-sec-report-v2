namespace Erx.Sec.Reports.Domain.Models.MySql
{
    public class LatestTradePrice
    {
        public int InstrumentId { get; set; }
        public decimal Price { get; set; }
        public long TradeTimeTicks { get; set; }
        public long TimestampTicks { get; set; }
    }
}
