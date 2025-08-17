using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;

namespace Erx.Sec.Reports.Domain.Models
{
    [ReportFileName(FileName = "DA_DTWreport_{dbd}_{license}_{datetime}")]
    public class DtwReport : ReportModelBase
    {
        [Name("report_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? ReportDateTime { get; set; }

        [MaxLength(2)]
        [Name("customer_type")]
        public string CustomerType { get; set; }

        [MaxLength(64)]
        [RegularExpression("^[0-9A-Za-z]{1,64}$")]
        [Name("customer_code")]
        public string CustomerCode { get; set; }

        [Name("customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerCodeAmlo { get; set; }

        [Name("customer_country")]
        public string CustomerCountry { get; set; }

        [Name("customer_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerWalletAddress { get; set; }

        [Name("customer_wallet_issuer")]
        [TypeConverter(typeof(EnumerableConverter))]
        public IEnumerable<string> CustomerWalletIssuers { get; set; }

        [Name("is_digital_asset")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool? IsDigitalAsset { get; set; }

        [Ignore]
        public DateTime? TransactionDateTime { get; set; }

        [Name("transaction_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? TransactionDate => TransactionDateTime;

        [Name("transaction_time")]
        [Format("HH:mm:ss.ffffff")]
        public DateTime? TransactionTime => TransactionDateTime;

        [Name("transaction_no")]
        public string TransactionNumber { get; set; }

        [MaxLength(12)]
        [Name("asset_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string AssetIsin { get; set; }

        [Name("asset_id")]
        public string AssetId { get; set; }

        [Name("asset_short_name")]
        public string AssetShortName { get; set; }

        [Name("transaction_purpose")]
        public string TransactionPurpose { get; set; }

        [Name("transaction_purpose_detail")]
        [TypeConverter(typeof(NullValueConverter))]
        public string TransactionPurposeDetail { get; set; }

        [Name("quantity")]
        [Format("F8")]
        public decimal Quantity { get; set; }

        [Ignore]
        public decimal? FeeAmount { get; set; }

        [Ignore]
        public string FeeCurrency { get; set; }

        [Name("fee")]
        public string Fee => $"{FeeAmount:F8} {AssetShortName}";

        [Name("fee_thb")]
        [Format("F2")]
        public decimal? FeeThaiBaht { get; set; }

        [Name("destination_identity_type")]
        public string DestinationIdentityType { get; set; }

        [Name("destination_country")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DestinationCountry { get; set; }

        [Name("destination_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DestinationWalletAddress { get; set; }

        [Name("destination_bank_code")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DestinationBankCode { get; set; }

        [Name("destination_bank_short_name")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DestinationBankShortName { get; set; }

        [Name("destination_bank_account_no")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DestinationBankAccountNumber { get; set; }

        [Ignore]
        public AccountTransactionMessage AccountTransactionMessage { get; set; }

        [Ignore]
        public DepositInfo DepositInfo { get; set; }

        [Ignore]
        public WithdrawTicket GetWithdrawTicket { get; set; }
    }
}
