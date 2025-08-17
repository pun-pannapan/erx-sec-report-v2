using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class Country
    {
        [JsonPropertyName("country_code")]
        public string CountryCode { get; set; }
        [JsonPropertyName("country_short_name")]
        public string CountryShortName { get; set; }
        [JsonPropertyName("country_full_name_en")]
        public string CountryFullNameEn { get; set; }
        [JsonPropertyName("country_full_name_th")]
        public string CountryFullNameTh { get; set; }
        [JsonPropertyName("last_upd_date")]
        public string LastUpdDate { get; set; }
    }
}
