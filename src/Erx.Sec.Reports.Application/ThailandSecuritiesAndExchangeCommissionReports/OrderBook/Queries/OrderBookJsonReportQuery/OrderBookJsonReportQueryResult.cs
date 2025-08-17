using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookJsonReportQuery
{
    public class OrderBookJsonReportQueryResult
    {
        public string Id { get; set; }

        [JsonPropertyName("table_id")]
        public string LicenseNumber { get; set; }

        [JsonPropertyName("intermediary_id")]
        public string DbdNumber { get; set; }

        [JsonPropertyName("asset_isin")]
        public string AssetIsin { get; set; }

        [JsonPropertyName("asset_id")]
        public string AssetId { get; set; }

        [JsonPropertyName("order_date")]
        public string OrderDate { get; set; }

        [JsonPropertyName("order_time")]
        public string OrderTime { get; set; }

        [JsonPropertyName("order_no")]
        public string OrderNo { get; set; }

        [JsonPropertyName("is_routing")]
        public string IsRouting { get; set; }

        [JsonPropertyName("is_routing_local")]
        public string IsRoutingLocal { get; set; }

        [JsonPropertyName("routing_detail")]
        public string RoutingDetail { get; set; }

        [JsonPropertyName("customer_type")]
        public string CustomerType { get; set; }

        [JsonPropertyName("customer_code")]
        public string CustomerCode { get; set; }

        [JsonPropertyName("customer_code_amlo")]
        public string CustomerCodeAmlo { get; set; }

        [JsonPropertyName("user_role")]
        public string UserRole { get; set; }

        [JsonPropertyName("is_algorithmic")]
        public string IsAlgorithmic { get; set; }

        [JsonPropertyName("is_short_sell")]
        public string IsShortSell { get; set; }

        [JsonPropertyName("is_buy")]
        public string IsBuy { get; set; }

        [JsonPropertyName("order_status")]
        public string OrderStatus { get; set; }

        [JsonPropertyName("order_type_code")]
        public string OrderTypeCode { get; set; }

        [JsonPropertyName("sub_type_code")]
        public string SubTypeCode { get; set; }

        [JsonPropertyName("currency_id")]
        public string CurrencyId { get; set; }

        [JsonPropertyName("order_currency_short_name")]
        public string OrderCurrencyShortName { get; set; }

        [JsonPropertyName("order_price")]
        public string OrderPrice { get; set; }

        [JsonPropertyName("original_order_price")]
        public string OriginalOrderPrice { get; set; }

        [JsonPropertyName("is_trigger_price")]
        public string IsTriggerPrice { get; set; }

        [JsonPropertyName("trigger_price")]
        public string TriggerPrice { get; set; }

        [JsonPropertyName("quantity")]
        public string Quantity { get; set; }

        [JsonPropertyName("is_fill_or_kill")]
        public string IsFillOrKill { get; set; }

        [JsonPropertyName("iceberg_total_quantity")]
        public string IcebergTotalQuantity { get; set; }

        [JsonPropertyName("iceberg_remaining_quantity")]
        public string IcebergRemainingQuantity { get; set; }

        [JsonPropertyName("iceberg_slice_quantity")]
        public string IcebergSliceQuantity { get; set; }

        [JsonPropertyName("active_from_code")]
        public string ActiveFromCode { get; set; }

        [JsonPropertyName("active_until_code")]
        public string ActiveUntilCode { get; set; }

        [JsonPropertyName("active_until_date")]
        public string ActiveUntilDate { get; set; }

        [JsonPropertyName("customer_ip_address")]
        public string CustomerIpAddress { get; set; }
    }
}
