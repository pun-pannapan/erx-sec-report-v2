using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class SecNationality
    {
        [JsonPropertyName("nationality_code")]
        public string Code { get; set; }
        [JsonPropertyName("nationality_name_th")]
        public string NationalityNameTh { get; set; }
        [JsonPropertyName("nationality_name_en")]
        public string NationalityNameEnglish { get; set; }
    }
}
