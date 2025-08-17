using System.Text.Json.Serialization;
using Erx.Sec.Reports.Domain.Attributes;
using Newtonsoft.Json;

namespace Erx.Sec.Reports.Domain.Models.Exchange
{
    [ContainerName("amqp-apex1-oms1")]
    public class SecReport : IBaseModel
    {
        [JsonProperty("DMLType")]
        public int DMLType { get; set; }
        [JsonProperty("MessageType")]
        [JsonPropertyName("MessageType")]
        public string MessageType { get; set; }
        [PartitionKey(true)]
        public long Position { get; set; }
        [JsonProperty("ObjectRaw")]
        public string Object { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("_ts")]
        public long Timestamp { get; set; }
    }
}
