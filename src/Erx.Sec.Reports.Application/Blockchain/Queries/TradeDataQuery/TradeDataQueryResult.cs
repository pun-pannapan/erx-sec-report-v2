namespace Erx.Sec.Reports.Application.Blockchain.Queries.TradeDataQuery
{
    public class TradeDataQueryResult
    {
        public string TradeId { get; set; }
        public long TimestampTick { get; set; }
        public string Timestamp { get; set; }
        public string BuySideInvestorId { get; set; }
        public string SellSideInvestorId { get; set; }
        public string InstrumentId { get; set; }
        public string Product1 { get; set; }
        public string Product2 { get; set; }
    }
}
