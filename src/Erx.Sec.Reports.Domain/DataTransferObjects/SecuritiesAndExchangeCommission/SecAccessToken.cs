using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class SecAccessToken
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }
    }
}
