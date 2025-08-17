using System;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Newtonsoft.Json;

namespace Erx.Sec.Reports.Domain.Models
{
    [ReportFileName(FileName = "DA_Orderbook_{dbd}_{license}_{datetime}")]
    public class OrderBook : ReportModelBase
    {
        [Name("asset_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string AssetIsin { get; set; }

        [Name("asset_id")]
        public string AssetId { get; set; }

        [Ignore]
        public DateTime? OrderDateTime { get; set; }

        [JsonIgnore]
        [Name("order_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? OrderDate => OrderDateTime;

        [JsonIgnore]
        [Name("order_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? OrderTime => OrderDateTime;

        [Name("order_no")]
        public string OrderNo { get; set; }

        [Name("is_routing")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? IsRouting { get; set; }

        [Name("is_routing_local")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool? IsRoutingLocal { get; set; }

        [Name("routing_detail")]
        [TypeConverter(typeof(NullValueConverter))]
        public string RoutingDetail { get; set; }

        [Name("customer_type")]
        public string CustomerType { get; set; }

        [Name("customer_code")]
        public string CustomerCode { get; set; }

        [Name("customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerCodeAmlo { get; set; }

        [Name("user_role")]
        public string UserRole { get; set; }

        [Name("is_algorithmic")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? IsAlgorithmic { get; set; }

        [Name("is_short_sell")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? IsShortSell { get; set; }

        [Name("is_buy")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? IsBuy { get; set; }

        [Name("order_status")]
        public string OrderStatus { get; set; }

        [Name("order_type_code")]
        public string OrderTypeCode { get; set; }

        [Name("sub_type_code")]
        public string SubTypeCode { get; set; }

        [Name("currency_id")]
        public string CurrencyId { get; set; }

        [Name("order_currency_short_name")]
        public string OrderCurrencyShortName { get; set; }

        [Name("order_price")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? OrderPrice { get; set; }

        [Name("original_order_price")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? OriginalOrderPrice { get; set; }

        [Name("is_trigger_price")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool IsTriggerPrice { get; set; }

        [Name("trigger_price")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? TriggerPrice { get; set; }

        [Name("quantity")]
        [Format("F8")]
        public decimal? Quantity { get; set; }

        [Name("is_fill_or_kill")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool IsFillOrKill { get; set; }

        [Name("iceberg_total_quantity")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? IcebergTotalQuantity { get; set; }

        [Name("iceberg_remaining_quantity")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? IcebergRemainingQuantity { get; set; }

        [Name("iceberg_slice_quantity")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? IcebergSliceQuantity { get; set; }

        [Name("active_from_code")]
        public string ActiveFromCode { get; set; }

        [Name("active_until_code")]
        public string ActiveUntilCode { get; set; }

        [Name("active_until_date")]
        [Format("yyyy-MM-dd")]
        [TypeConverter(typeof(NullValueConverter))]
        public DateTime? ActiveUntilDate { get; set; }

        [Name("customer_ip_address")]
        public string CustomerIpAddress { get; set; }

        [Ignore]
        public OrderState OrderState { get; set; }

        [Ignore]
        public ApexInstrument OmsInstrument { get; set; }
    }
}
