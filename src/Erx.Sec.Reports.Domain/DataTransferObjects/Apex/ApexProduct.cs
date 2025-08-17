using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.Apex
{
    public class ApexProduct
    {
        public int OmsId { get; set; }
        public int ProductId { get; set; }
        public string Product { get; set; }
        public string ProductFullName { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ProductType ProductType { get; set; }
        public int DecimalPlaces { get; set; }
        public decimal TickSize { get; set; }
        public bool NoFees { get; set; }
        public bool IsDisabled { get; set; }
        public bool MarginEnabled { get; set; }
    }

    public enum ProductType
    {
        Unknown,
        NationalCurrency,
        CryptoCurrency,
        Contract
    }
}
