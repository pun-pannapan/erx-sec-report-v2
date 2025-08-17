using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.Models.MySql
{
    public class TaxInvoice
    {
        public int AccountId { get; set; }
        public string Symbol { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public Side Side { get; set; }
        public int ExecutionId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public int FeeProductId { get; set; }
        public decimal Fee { get; set; }
        public decimal FeeExcludeVat { get; set; }
        public decimal FeeVat { get; set; }
        public decimal NetAmount { get; set; }
    }
}
