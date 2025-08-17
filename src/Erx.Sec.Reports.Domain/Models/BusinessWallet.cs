using System;
using System.ComponentModel.DataAnnotations;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;

namespace Erx.Sec.Reports.Domain.Models
{
    [ReportFileName(FileName = "DA_BusWallet_{dbd}_{datetime}", IsMonthly = true)]
    public class BusinessWallet : ReportModelBase
    {
        [Required]
        [Name("report_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? ReportDate { get; set; }

        [Required]
        [TypeConverter(typeof(BooleanConverter))]
        [Name("is_update")]
        public bool IsUpdate { get; set; }

        [Required]
        [TypeConverter(typeof(BooleanConverter))]
        [Name("is_wallet_for_cus")]
        public bool IsWalletForCus { get; set; }

        #region Wallet for customer

        [Name("wallet_for_cus_is_smart_contract")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? CustomerWalletIsSmartWallet { get; set; }

        [Name("wallet_for_cus_smart_contract_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletSmartContractAddress { get; set; }

        [MaxLength(2)]
        [Name("wallet_for_cus_wallet_type")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletType { get; set; }

        [MaxLength(2)]
        [Name("wallet_for_cus_wallet_flag")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletFlag { get; set; }

        //[Relate("CustomerWalletFlag", "99")]
        [TypeConverter(typeof(NullValueConverter))]
        [Name("wallet_for_cus_wallet_flag_detail")]
        public string CustomerWalletFlagDetail { get; set; }

        [Format("yyyy-MM-dd")]
        [Name("wallet_for_cus_creation_date")]
        [TypeConverter(typeof(NullValueConverter))]
        public DateTime? CustomerWalletCreatedDate { get; set; }

        [Name("wallet_for_cus_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletAddress { get; set; }

        [Name("wallet_for_cus_asset_id")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletAssetId { get; set; }

        [Name("wallet_for_cus_asset_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletAssetIsin { get; set; }

        [Name("wallet_for_cus_asset_short_name")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletAssetShortName { get; set; }

        #endregion
        [MaxLength(2)]
        [TypeConverter(typeof(NullValueConverter))]
        [Name("wallet_for_bus_wallet_flag")]
        public string BusinessWalletFlag { get; set; }

        //[Relate("BusinessWalletFlag","99")]
        [TypeConverter(typeof(NullValueConverter))]
        [Name("wallet_for_bus_wallet_flag_detail")]
        public string BusinessWalletFlagDetail { get; set; }

        [Name("wallet_for_bus_creation_date")]
        [Format("yyyy-MM-dd")]
        [TypeConverter(typeof(NullValueConverter))]
        public DateTime? BusinessWalletCreatedDate { get; set; }

        [Name("wallet_for_bus_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BusinessWalletAddress { get; set; }

        [Name("wallet_for_bus_asset_id")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BusinessWalletAssetId { get; set; }

        [Name("wallet_for_bus_asset_short_name")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BusinessWalletAssetShortName { get; set; }

        [Ignore]
        public WalletAddress WalletAddress { get; set; }
    }
}
