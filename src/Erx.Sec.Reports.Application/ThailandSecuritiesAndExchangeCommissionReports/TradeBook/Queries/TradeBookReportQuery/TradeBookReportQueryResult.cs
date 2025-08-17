using System;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookReportQuery
{
    public class TradeBookReportQueryResult
    {
        public string Id { get; set; }

        [Name("table_id")]
        public string LicenseNumber { get; set; }

        [Name("intermediary_id")]
        public string DbdNumber { get; set; }

        #region Trade Order Details

        [Ignore]
        public DateTime? TradeDateTime { get; set; }

        [Name("trade_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? TradeDate => TradeDateTime;

        [Name("trade_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? TradeTime => TradeDateTime;

        [Name("trade_type")]
        public string TradeType { get; set; }

        [Name("trade_no")]
        public string TradeNo { get; set; }

        [Name("execution_fee")]
        public string ExecutionFee =>
           $"b_{BuyExecutionFee:F8} {BuyExecutionFeeCurrency};s_{SellExecutionFee:F8} {SellExecutionFeeCurrency}";

        [Name("execution_value_thb")]
        [Format("F2")]
        public decimal? ExecutionValueThaiBaht { get; set; }

        [Ignore]
        public decimal? SellExecutionFeeThaiBaht { get; set; }

        [Name("execution_fee_thb")]
        public string ExecutionFeeThaiBaht =>
            $"b_{BuyExecutionFeeThaiBaht:F2};s_{SellExecutionFeeThaiBaht:F2}";

        [Name("currency_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CurrencyIsin { get; set; }

        [Name("currency_id")]
        public string CurrencyId { get; set; }

        [Name("asset_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string AssetIsin { get; set; }

        [Name("asset_id")]
        public string AssetId { get; set; }

        [Name("execution_price")]
        [Format("F8")]
        public decimal? ExecutionPrice { get; set; }

        [Name("execution_quantity")]
        [Format("F8")]
        public decimal? ExecutionQuantity { get; set; }

        [Name("execution_value")]
        [Format("F8")]
        public decimal? ExecutionValue { get; set; }

        #endregion

        #region Buy Order Detail

        [Ignore]
        public DateTime? BuyOrderDateTime { get; set; }

        [Name("b_order_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? BuyOrderDate => BuyOrderDateTime;

        [Name("b_order_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? BuyOrderTime => BuyOrderDateTime;

        [Name("b_order_no")]
        public string BuyOrderNo { get; set; }

        [Name("b_is_routing")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool? BuyIsRouting { get; set; }

        [Name("b_customer_type")]
        public string BuyCustomerType { get; set; }

        [Name("b_customer_code")]
        public string BuyCustomerCode { get; set; }

        [Name("b_customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyCustomerCodeAmlo { get; set; }

        [Name("b_user_role")]
        public string BuyUserRole { get; set; }

        [Name("b_is_algorithmic")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? BuyIsAlgorithmic { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyAssetBusinessWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyCurrencyBusinessWalletAddress { get; set; }

        [Name("b_business_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyBusinessWalletAddress
        {
            get
            {
                var currency = string.IsNullOrWhiteSpace(BuyCurrencyBusinessWalletAddress)
                    ? "-"
                    : BuyCurrencyBusinessWalletAddress;
                return $"a_{BuyAssetBusinessWalletAddress};c_{currency}";
            }
        }

        [Ignore]
        public string BuyAssetCustomerWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyCurrencyCustomerWalletAddress { get; set; }

        [Name("b_customer_wallet_address")]
        public string BuyCustomerWalletAddress
        {
            get
            {
                var currency = string.IsNullOrWhiteSpace(BuyCurrencyCustomerWalletAddress)
                    ? "-"
                    : BuyCurrencyCustomerWalletAddress;
                return $"a_{BuyAssetCustomerWalletAddress};c_{currency}";
            }
        }

        [Ignore]
        public decimal? BuyExecutionFee { get; set; }

        [Ignore]
        public string BuyExecutionFeeCurrency { get; set; }

        [Ignore]
        public decimal? BuyExecutionFeeThaiBaht { get; set; }

        #endregion

        #region Sell Order Detail

        [Ignore]
        public decimal? SellExecutionFee { get; set; }

        [Ignore]
        public string SellExecutionFeeCurrency { get; set; }

        [Ignore]
        public string SellAssetCustomerWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string SellCurrencyCustomerWalletAddress { get; set; }

        [Name("s_customer_wallet_address")]
        public string SellCustomerWalletAddress
        {
            get
            {
                var currency = string.IsNullOrWhiteSpace(SellCurrencyCustomerWalletAddress)
                    ? "-"
                    : SellCurrencyCustomerWalletAddress;
                return $"a_{SellAssetCustomerWalletAddress};c_{currency}";
            }
        }

        [Ignore]
        public string SellAssetBusinessWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string SellCurrencyBusinessWalletAddress { get; set; }

        [Name("s_business_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string SellBusinessWalletAddress
        {
            get
            {
                var currency = string.IsNullOrWhiteSpace(SellCurrencyBusinessWalletAddress)
                    ? "-"
                    : SellCurrencyBusinessWalletAddress;
                return $"a_{SellAssetBusinessWalletAddress};c_{currency}";
            }
        }

        [Ignore]
        public DateTime? SellOrderDateTime { get; set; }

        [Name("s_order_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? SellOrderDate => SellOrderDateTime;

        [Name("s_order_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? SellOrderTime => SellOrderDateTime;

        [Name("s_order_no")]
        public string SellOrderNo { get; set; }

        [Name("s_is_routing")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool? SellIsRouting { get; set; }

        [Name("s_customer_type")]
        public string SellCustomerType { get; set; }

        [Name("s_customer_code")]
        public string SellCustomerCode { get; set; }

        [Name("s_customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string SellCustomerCodeAmlo { get; set; }

        [Name("s_user_role")]
        public string SellUserRole { get; set; }

        [Name("s_is_algorithmic")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? SellIsAlgorithmic { get; set; }

        [Name("s_is_short_sell")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? SellIsShortSell { get; set; }

        #endregion
    }
}
