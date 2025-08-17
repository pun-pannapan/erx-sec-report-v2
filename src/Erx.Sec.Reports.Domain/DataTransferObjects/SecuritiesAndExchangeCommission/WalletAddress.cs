using System;
using System.Text.Json.Serialization;
using Erx.Sec.Reports.Domain.Enums;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class WalletAddress
    {
        public string Address { get; set; }
        public int? AccountId { get; set; }
        public string Username { get; set; }
        public int ProductId { get; set; }
        public string TokenType { get; set; }
        public bool IsActive { get; set; }
        public bool IsSmartContract { get; set; }
        public bool IsExternalWallet { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public WalletType WalletType { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}
