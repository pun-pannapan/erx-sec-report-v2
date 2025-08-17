using System;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GetTradesByDbQuery
{
    public class GetTradesByDbQueryResult
    {
        public int TradeId { get; set; }
        public int InstrumentId { get; set; }
        public DateTime TradeTime { get; set; }
        public decimal Quantity { get; set; }
        public decimal Value { get; set; }
        public decimal Price { get; set; }
        public GetTradesByDbQueryResultOrder SellerOrder { get; set; }
        public GetTradesByDbQueryResultOrder BuyerOrder { get; set; }
    }

    public class GetTradesByDbQueryResultOrder
    {
        public int FeeProductId { get; set; }
        public decimal Fee { get; set; }
        public int OrderId { get; set; }
        public DateTime OrderDateTime { get; set; }
        public int AccountId { get; set; }
    }
}
