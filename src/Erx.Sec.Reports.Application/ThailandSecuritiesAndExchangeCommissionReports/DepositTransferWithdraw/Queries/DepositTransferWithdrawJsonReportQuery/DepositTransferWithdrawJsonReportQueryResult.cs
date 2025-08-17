using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawJsonReportQuery
{
    public class DepositTransferWithdrawJsonReportQueryResult
    {
        public string Id { get; set; }

        [JsonPropertyName("table_id")]
        public string LicenseNumber { get; set; }

        [JsonPropertyName("intermediary_id")]
        public string DbdNumber { get; set; }

        [JsonPropertyName("report_date")]
        public string ReportDateTime { get; set; }

        [JsonPropertyName("customer_type")]
        public string CustomerType { get; set; }

        [JsonPropertyName("customer_code")]
        public string CustomerCode { get; set; }

        [JsonPropertyName("customer_code_amlo")]
        public string CustomerCodeAmlo { get; set; }

        [JsonPropertyName("customer_country")]
        public string CustomerCountry { get; set; }

        [JsonPropertyName("customer_wallet_address")]
        public string CustomerWalletAddress { get; set; }

        [JsonPropertyName("customer_wallet_issuer")]
        public string CustomerWalletIssuers { get; set; }

        [JsonPropertyName("is_digital_asset")]
        public string IsDigitalAsset { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonPropertyName("transaction_time")]
        public string TransactionTime { get; set; }

        [JsonPropertyName("transaction_no")]
        public string TransactionNumber { get; set; }

        [JsonPropertyName("asset_isin")]
        public string AssetIsin { get; set; }

        [JsonPropertyName("asset_id")]
        public string AssetId { get; set; }

        [JsonPropertyName("asset_short_name")]
        public string AssetShortName { get; set; }

        [JsonPropertyName("transaction_purpose")]
        public string TransactionPurpose { get; set; }

        [JsonPropertyName("transaction_purpose_detail")]
        public string TransactionPurposeDetail { get; set; }

        [JsonPropertyName("quantity")]
        public string Quantity { get; set; }

        [JsonPropertyName("fee")]
        public string Fee { get; set; }

        [JsonPropertyName("fee_thb")]
        public string FeeThaiBaht { get; set; }

        [JsonPropertyName("destination_identity_type")]
        public string DestinationIdentityType { get; set; }

        [JsonPropertyName("destination_country")]
        public string DestinationCountry { get; set; }

        [JsonPropertyName("destination_wallet_address")]
        public string DestinationWalletAddress { get; set; }

        [JsonPropertyName("destination_bank_code")]
        public string DestinationBankCode { get; set; }

        [JsonPropertyName("destination_bank_short_name")]
        public string DestinationBankShortName { get; set; }

        [JsonPropertyName("destination_bank_account_no")]
        public string DestinationBankAccountNumber { get; set; }
    }
}
