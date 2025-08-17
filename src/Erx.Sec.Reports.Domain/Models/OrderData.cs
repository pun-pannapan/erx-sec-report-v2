using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Newtonsoft.Json.Converters;
using System;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.Models
{
    [ContainerName("order-data")]
    public class OrderData : IBaseModel
    {
        public string Id { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public TimeInForce TimeInForce { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}
