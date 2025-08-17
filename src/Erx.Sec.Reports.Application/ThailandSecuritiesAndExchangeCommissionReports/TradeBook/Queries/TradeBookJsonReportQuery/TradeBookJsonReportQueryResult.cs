using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookJsonReportQuery
{
    public class TradeBookJsonReportQueryResult
    {
        public string Id { get; set; }

        [JsonPropertyName("table_id")]
        public string LicenseNumber { get; set; }

        [JsonPropertyName("intermediary_id")]
        public string DbdNumber { get; set; }

        #region Trade Order Details

        [JsonPropertyName("trade_date")]
        public string TradeDate { get; set; }

        [JsonPropertyName("trade_time")]
        public string TradeTime { get; set; }

        [JsonPropertyName("trade_type")]
        public string TradeType { get; set; }

        [JsonPropertyName("trade_no")]
        public string TradeNo { get; set; }

        [JsonPropertyName("execution_fee")]
        public string ExecutionFee { get; set; }

        [JsonPropertyName("execution_value_thb")]
        public string ExecutionValueThaiBaht { get; set; }

        [JsonPropertyName("execution_fee_thb")]
        public string ExecutionFeeThaiBaht { get; set; }

        [JsonPropertyName("currency_isin")]
        public string CurrencyIsin { get; set; }

        [JsonPropertyName("currency_id")]
        public string CurrencyId { get; set; }

        [JsonPropertyName("asset_isin")]
        public string AssetIsin { get; set; }

        [JsonPropertyName("asset_id")]
        public string AssetId { get; set; }

        [JsonPropertyName("execution_price")]
        public string ExecutionPrice { get; set; }

        [JsonPropertyName("execution_quantity")]
        public string ExecutionQuantity { get; set; }

        [JsonPropertyName("execution_value")]
        public string ExecutionValue { get; set; }

        #endregion

        #region Buy Order Detail

        [JsonPropertyName("b_order_date")]
        public string BuyOrderDate { get; set; }

        [JsonPropertyName("b_order_time")]
        public string BuyOrderTime { get; set; }

        [JsonPropertyName("b_order_no")]
        public string BuyOrderNo { get; set; }

        [JsonPropertyName("b_is_routing")]
        public string BuyIsRouting { get; set; }

        [JsonPropertyName("b_customer_type")]
        public string BuyCustomerType { get; set; }

        [JsonPropertyName("b_customer_code")]
        public string BuyCustomerCode { get; set; }

        [JsonPropertyName("b_customer_code_amlo")]
        public string BuyCustomerCodeAmlo { get; set; }

        [JsonPropertyName("b_user_role")]
        public string BuyUserRole { get; set; }

        [JsonPropertyName("b_is_algorithmic")]
        public string BuyIsAlgorithmic { get; set; }

        [JsonPropertyName("b_business_wallet_address")]
        public string BuyBusinessWalletAddress { get; set; }

        [JsonPropertyName("b_customer_wallet_address")]
        public string BuyCustomerWalletAddress { get; set; }

        #endregion

        #region Sell Order Detail

        [JsonPropertyName("s_customer_wallet_address")]
        public string SellCustomerWalletAddress { get; set; }

        [JsonPropertyName("s_business_wallet_address")]
        public string SellBusinessWalletAddress { get; set; }

        [JsonPropertyName("s_order_date")]
        public string SellOrderDate { get; set; }

        [JsonPropertyName("s_order_time")]
        public string SellOrderTime { get; set; }

        [JsonPropertyName("s_order_no")]
        public string SellOrderNo { get; set; }

        [JsonPropertyName("s_is_routing")]
        public string SellIsRouting { get; set; }

        [JsonPropertyName("s_customer_type")]
        public string SellCustomerType { get; set; }

        [JsonPropertyName("s_customer_code")]
        public string SellCustomerCode { get; set; }

        [JsonPropertyName("s_customer_code_amlo")]
        public string SellCustomerCodeAmlo { get; set; }

        [JsonPropertyName("s_user_role")]
        public string SellUserRole { get; set; }

        [JsonPropertyName("s_is_algorithmic")]
        public string SellIsAlgorithmic { get; set; }

        [JsonPropertyName("s_is_short_sell")]
        public string SellIsShortSell { get; set; }

        #endregion
    }
}
