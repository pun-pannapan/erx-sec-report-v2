using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class CountryMapping
    {
        [JsonPropertyName("ErxCountry")]
        public string ErxCountry { get; set; }
        [JsonPropertyName("SecCountry")]
        public string SecCountry { get; set; }
    }
}
