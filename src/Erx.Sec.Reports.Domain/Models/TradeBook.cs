using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.MySql;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace Erx.Sec.Reports.Domain.Models
{
    [ReportFileName(FileName = "DA_Tradebook_{dbd}_{license}_{datetime}")]
    public class TradeBook : ReportModelBase
    {
        #region Trade Order Details

        [Ignore]
        [Required]
        public DateTime? TradeDateTime { get; set; }

        [JsonIgnore]
        [Name("trade_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? TradeDate => TradeDateTime;

        [JsonIgnore]
        [Name("trade_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? TradeTime => TradeDateTime;

        [Required]
        [MaxLength(2)]
        [Name("trade_type")]
        public string TradeType { get; set; }

        [Required]
        [MaxLength(64)]
        [RegularExpression("^[0-9A-Za-z-_]{1,64}$")]
        [Name("trade_no")]
        public string TradeNo { get; set; }

        [JsonIgnore]
        [Name("execution_fee")]
        public string ExecutionFee =>
           $"b_{BuyExecutionFee:F8} {BuyExecutionFeeCurrency};s_{SellExecutionFee:F8} {SellExecutionFeeCurrency}";

        [Required]
        [Name("execution_value_thb")]
        [Format("F2")]
        public decimal? ExecutionValueThaiBaht { get; set; }

        [Ignore]
        [Required]
        public decimal? SellExecutionFeeThaiBaht { get; set; }

        [JsonIgnore]
        [Name("execution_fee_thb")]
        public string ExecutionFeeThaiBaht =>
            $"b_{BuyExecutionFeeThaiBaht:F2};s_{SellExecutionFeeThaiBaht:F2}";

        [MaxLength(12)]
        [Name("currency_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CurrencyIsin { get; set; }

        [Required]
        [MaxLength(64)]
        [Name("currency_id")]
        public string CurrencyId { get; set; }

        [MaxLength(12)]
        [Name("asset_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string AssetIsin { get; set; }

        [Required]
        [MaxLength(12)]
        [Name("asset_id")]
        public string AssetId { get; set; }

        [Required]
        [Name("execution_price")]
        [Format("F8")]
        public decimal? ExecutionPrice { get; set; }

        [Required]
        [Name("execution_quantity")]
        [Format("F8")]
        public decimal? ExecutionQuantity { get; set; }

        [Required]
        [Name("execution_value")]
        [Format("F8")]
        public decimal? ExecutionValue { get; set; }

        #endregion

        #region Buy Order Detail

        [Ignore]
        [Required]
        public DateTime? BuyOrderDateTime { get; set; }

        [Name("b_order_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? BuyOrderDate => BuyOrderDateTime;

        [Name("b_order_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? BuyOrderTime => BuyOrderDateTime;

        [Required]
        [MaxLength(64)]
        [RegularExpression("^[0-9A-Za-z-_]{1,64}$")]
        [Name("b_order_no")]
        public string BuyOrderNo { get; set; }

        [Name("b_is_routing")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool? BuyIsRouting { get; set; }

        [Required]
        [MaxLength(2)]
        [Name("b_customer_type")]
        public string BuyCustomerType { get; set; }

        [Required]
        [MaxLength(64)]
        [RegularExpression("^[0-9A-Za-z]{1,64}$")]
        [Name("b_customer_code")]
        public string BuyCustomerCode { get; set; }

        [MaxLength(64)]
        [Name("b_customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyCustomerCodeAmlo { get; set; }

        [Required]
        [MaxLength(2)]
        [Name("b_user_role")]
        public string BuyUserRole { get; set; }

        [Required]
        [Name("b_is_algorithmic")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? BuyIsAlgorithmic { get; set; }

        [Ignore]
        [Required]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyAssetBusinessWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyCurrencyBusinessWalletAddress { get; set; }

        [Required]
        [MaxLength(500)]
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
        [Required]
        public string BuyAssetCustomerWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string BuyCurrencyCustomerWalletAddress { get; set; }

        [MaxLength(500)]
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
        [Required]
        public decimal? BuyExecutionFee { get; set; }

        [Ignore]
        [Required]
        public string BuyExecutionFeeCurrency { get; set; }

        [Ignore]
        [Required]
        public decimal? BuyExecutionFeeThaiBaht { get; set; }

        #endregion

        #region Sell Order Detail

        [Ignore]
        [Required]
        public decimal? SellExecutionFee { get; set; }

        [Ignore]
        [Required]
        public string SellExecutionFeeCurrency { get; set; }

        [Ignore]
        [Required]
        public string SellAssetCustomerWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string SellCurrencyCustomerWalletAddress { get; set; }

        [MaxLength(500)]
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
        [Required]
        public string SellAssetBusinessWalletAddress { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string SellCurrencyBusinessWalletAddress { get; set; }

        [MaxLength(500)]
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
        [Required]
        public DateTime? SellOrderDateTime { get; set; }

        [JsonIgnore]
        [Name("s_order_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? SellOrderDate => SellOrderDateTime;

        [JsonIgnore]
        [Name("s_order_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? SellOrderTime => SellOrderDateTime;

        [Required]
        [MaxLength(64)]
        [RegularExpression("^[0-9A-Za-z-_]{1,64}$")]
        [Name("s_order_no")]
        public string SellOrderNo { get; set; }

        [Name("s_is_routing")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool? SellIsRouting { get; set; }

        [Required]
        [MaxLength(2)]
        [Name("s_customer_type")]
        public string SellCustomerType { get; set; }

        [Required]
        [MaxLength(64)]
        [RegularExpression("^[0-9A-Za-z]{1,64}$")]
        [Name("s_customer_code")]
        public string SellCustomerCode { get; set; }

        [MaxLength(64)]
        [Name("s_customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string SellCustomerCodeAmlo { get; set; }

        [Required]
        [MaxLength(2)]
        [Name("s_user_role")]
        public string SellUserRole { get; set; }

        [Required]
        [Name("s_is_algorithmic")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? SellIsAlgorithmic { get; set; }

        [Required]
        [Name("s_is_short_sell")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? SellIsShortSell { get; set; }

        #endregion

        [Ignore]
        public int BuyerAccountId { get; set; }
        [Ignore]
        public int SellerAccountId { get; set; }
        [Ignore]
        public Instrument Instrument { get; set; }
        [Ignore]
        public OrderTrade BuyOrderTrade { get; set; }
        [Ignore]
        public OrderTrade SellOrderTrade { get; set; }
    }
}
