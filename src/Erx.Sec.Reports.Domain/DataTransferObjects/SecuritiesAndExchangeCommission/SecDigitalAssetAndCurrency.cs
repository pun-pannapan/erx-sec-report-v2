using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class SecDigitalAssetAndCurrency
    {
        [JsonPropertyName("sec_asset_id")]
        public string SecAssetId { get; set; }
        [JsonPropertyName("sec_asset_short_name")]
        public string SecAssetShortName { get; set; }
        [JsonPropertyName("intl_asset_short_name")]
        public string IntlAssetShortName { get; set; }
        [JsonPropertyName("asset_full_name_en")]
        public string AssetFullNameEn { get; set; }
        [JsonPropertyName("asset_full_name_th")]
        public string AssetFullNameTh { get; set; }
        [JsonPropertyName("token_type_code")]
        public object TokenTypeCode { get; set; }
        [JsonPropertyName("asset_isin")]
        public object AssetIsin { get; set; }
        [JsonPropertyName("last_upd_date")]
        public string LastUpdDate { get; set; }
    }
}
