using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletsJsonReportQuery
{
    public class BusinessWalletsJsonReportQueryResult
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

        [JsonPropertyName("is_wallet_for_cus")]
        public string IsWalletForCus { get; set; }

        #region Wallet for customer

        [JsonPropertyName("wallet_for_cus_is_smart_contract")]
        public string CustomerWalletIsSmartWallet { get; set; }

        [JsonPropertyName("wallet_for_cus_smart_contract_address")]
        public string CustomerWalletSmartContractAddress { get; set; }

        [JsonPropertyName("wallet_for_cus_wallet_type")]
        public string CustomerWalletType { get; set; }

        [JsonPropertyName("wallet_for_cus_wallet_flag")]
        public string CustomerWalletFlag { get; set; }

        [JsonPropertyName("wallet_for_cus_wallet_flag_detail")]
        public string CustomerWalletFlagDetail { get; set; }

        [JsonPropertyName("wallet_for_cus_creation_date")]
        public string CustomerWalletCreatedDate { get; set; }

        [JsonPropertyName("wallet_for_cus_wallet_address")]
        public string CustomerWalletAddress { get; set; }

        [JsonPropertyName("wallet_for_cus_asset_id")]
        public string CustomerWalletAssetId { get; set; }

        [JsonPropertyName("wallet_for_cus_asset_isin")]
        public string CustomerWalletAssetIsin { get; set; }

        [JsonPropertyName("wallet_for_cus_asset_short_name")]
        public string CustomerWalletAssetShortName { get; set; }

        #endregion
        [JsonPropertyName("wallet_for_bus_wallet_flag")]
        public string BusinessWalletFlag { get; set; }

        [JsonPropertyName("wallet_for_bus_wallet_flag_detail")]
        public string BusinessWalletFlagDetail { get; set; }

        [JsonPropertyName("wallet_for_bus_creation_date")]
        public string BusinessWalletCreatedDate { get; set; }

        [JsonPropertyName("wallet_for_bus_wallet_address")]
        public string BusinessWalletAddress { get; set; }

        [JsonPropertyName("wallet_for_bus_asset_id")]
        public string BusinessWalletAssetId { get; set; }

        [JsonPropertyName("wallet_for_bus_asset_short_name")]
        public string BusinessWalletAssetShortName { get; set; }
    }
}
