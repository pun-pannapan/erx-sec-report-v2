using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class Location
    {
        [JsonPropertyName("location_code")]
        public string LocationCode { get; set; }
        [JsonPropertyName("location_region_code")]
        public string LocationRegionCode { get; set; }
        [JsonPropertyName("province_name_th")]
        public string ProvinceNameTh { get; set; }
        [JsonPropertyName("province_name_en")]
        public string ProvinceNameEn { get; set; }
        [JsonPropertyName("province_abbr_name_th")]
        public string ProvinceAbbrNameTh { get; set; }
        [JsonPropertyName("province_abbr_name_en")]
        public string ProvinceAbbrNameEn { get; set; }
        [JsonPropertyName("district_name_th")]
        public string DistrictNameTh { get; set; }
        [JsonPropertyName("district_name_en")]
        public string DistrictNameEn { get; set; }
        [JsonPropertyName("sub_district_name_th")]
        public string SubDistrictNameTh { get; set; }
        [JsonPropertyName("sub_district_name_en")]
        public string SubDistrictNameEn { get; set; }
        [JsonPropertyName("post_code")]
        public string PostCode { get; set; }
        [JsonPropertyName("last_upd_date")]
        public string LastUpdDate { get; set; }
    }
}
