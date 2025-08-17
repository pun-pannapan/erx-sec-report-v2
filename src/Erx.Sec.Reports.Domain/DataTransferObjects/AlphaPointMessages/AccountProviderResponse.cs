using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class AccountProviderResponse
    {
        [JsonPropertyName("result")]
        public bool Result { get; set; }
        [JsonPropertyName("errormsg")]
        public object ErrorMessage { get; set; }
        [JsonPropertyName("statuscode")]
        public int StatusCode { get; set; }
        public List<AccountProviderInfo> AccountProviderInfos { get; set; }
    }
}
