using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletJsonReportQuery
{
    public class CustomerWalletJsonReportQueryResult
    {
        public string Id { get; set; }

        [JsonPropertyName("table_id")]
        public string LicenseNumber { get; set; }

        [JsonPropertyName("intermediary_id")]
        public string DbdNumber { get; set; }

        [JsonPropertyName("report_date")]
        public string ReportDate { get; set; }

        [JsonPropertyName("is_update")]
        public string IsUpdate { get; set; }

        [JsonPropertyName("customer_code")]
        public string CustomerCode { get; set; }

        [JsonPropertyName("customer_code_amlo")]
        public string CustomerCodeAmlo { get; set; }

        [JsonPropertyName("wallet_type")]
        public string WalletType { get; set; }

        [JsonPropertyName("is_deposit_wallet")]
        public string IsDepositWallet { get; set; }

        [JsonPropertyName("wallet_flag")]
        public string WalletFlag { get; set; }

        [JsonPropertyName("is_gen_by_business")]
        public string IsGenByBusiness { get; set; }

        [JsonPropertyName("register_date")]
        public string RegisteredDate { get; set; }

        [JsonPropertyName("wallet_issuer")]
        public string WalletIssuer { get; set; }

        [JsonPropertyName("wallet_address")]
        public string WalletAddress { get; set; }

        [JsonPropertyName("asset_id")]
        public string AssetId { get; set; }

        [JsonPropertyName("asset_short_name")]
        public string AssetShortName { get; set; }

        [JsonPropertyName("asset_isin")]
        public string AssetIsin { get; set; }

        #region BusinessWallet
        [JsonPropertyName("business_wallet_flag")]
        public string BusinessWalletFlag { get; set; }

        [JsonPropertyName("business_wallet_flag_detail")]
        public string BusinessWalletFlagDetail { get; set; }

        [JsonPropertyName("business_wallet_address")]
        public string BusinessWalletAddress { get; set; }

        #endregion
    }
}
