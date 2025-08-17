using System;
using System.Collections.Generic;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Models.Exchange;

namespace Erx.Sec.Reports.Domain.Models
{
    [ReportFileName(FileName = "DA_CusWallet_{dbd}_{datetime}", IsMonthly = true)]
    public class CustomerWallet : ReportModelBase
    {
        [Name("report_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? ReportDate { get; set; }

        [TypeConverter(typeof(BooleanConverter))]
        [Name("is_update")]
        public bool IsUpdate { get; set; }

        [Name("customer_code")]
        public string CustomerCode { get; set; }

        [TypeConverter(typeof(NullValueConverter))]
        [Name("customer_code_amlo")]
        public string CustomerCodeAmlo { get; set; }

        [Name("wallet_type")]
        public string WalletType { get; set; }

        [TypeConverter(typeof(BooleanConverter))]
        [Name("is_deposit_wallet")]
        public bool IsDepositWallet { get; set; }

        [Name("wallet_flag")]
        public string WalletFlag { get; set; }

        [Name("is_gen_by_business")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool IsGenByBusiness { get; set; }

        [Format("yyyy-MM-dd")]
        [Name("register_date")]
        public DateTime RegisteredDate { get; set; }

        [Name("wallet_issuer")]
        [TypeConverter(typeof(EnumerableConverter))]
        public IEnumerable<string> WalletIssuer { get; set; }

        [Name("wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string WalletAddress { get; set; }

        [Name("asset_id")]
        public string AssetId { get; set; }

        [Name("asset_short_name")]
        public string AssetShortName { get; set; }

        [Name("asset_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string AssetIsin { get; set; }

        #region BusinessWallet
        [Name("business_wallet_flag")]
        public string BusinessWalletFlag { get; set; }

        [Name("business_wallet_flag_detail")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BusinessWalletFlagDetail { get; set; }

        [Name("business_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BusinessWalletAddress { get; set; }

        #endregion

        [Ignore]
        public Investor Investor { get; set; }
        [Ignore]
        public WalletAddress Address { get; set; }
    }
}
