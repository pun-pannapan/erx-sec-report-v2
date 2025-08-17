using System;
using System.Text.Json.Serialization;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.Enums;

namespace Erx.Sec.Reports.Domain.Models
{
    [ContainerName("wallets")]
    public class Wallet : IBaseModel
    {
        public string Id { get; set; }
        public string WalletAddress { get; set; }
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
