using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class EncryptionKey
    {
        [JsonPropertyName("encryptKey")]
        public string EncryptKey { get; set; }

        [JsonIgnore]
        public byte[] Key { get; set; }
        [JsonIgnore]
        public byte[] IV { get; set; }
    }
}
