using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingJsonReportQuery
{
    public class CustomerOutstandingJsonReportQueryResult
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

        [JsonPropertyName("customer_type")]
        public string CustomerType { get; set; }

        [JsonPropertyName("customer_code")]
        public string CustomerCode { get; set; }

        [JsonPropertyName("customer_code_amlo")]
        public string CustomerCodeAmlo { get; set; }

        [JsonPropertyName("customer_status")]
        public string CustomerStatus { get; set; }

        [JsonPropertyName("is_digital_asset_outstanding")]
        public string IsDigitalAssetOutstanding { get; set; }

        #region Outstanding of Fait Currency

        [JsonPropertyName("fiat_asset_id")]
        public string FiatAssetId { get; set; }

        [JsonPropertyName("fiat_quantity")]
        public string FiatQuantity { get; set; }

        #endregion

        #region Outstanding of Digital Asset

        [JsonPropertyName("da_asset_isin")]
        public string DaAssetIsin { get; set; }

        [JsonPropertyName("da_asset_id")]
        public string DaAssetId { get; set; }

        [JsonPropertyName("da_asset_short_name")]
        public string DaAssetShortName { get; set; }

        [JsonPropertyName("da_wallet_address")]
        public string DaWalletAddress { get; set; }

        [JsonPropertyName("da_quantity")]
        public string DaQuantity { get; set; }
        #endregion
    }
}
