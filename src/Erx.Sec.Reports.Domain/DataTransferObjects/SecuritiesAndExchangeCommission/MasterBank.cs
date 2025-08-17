using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class MasterBank
    {
        [JsonPropertyName("bank_code")]
        public string BankCode { get; set; }
        [JsonPropertyName("bank_short_name")]
        public string BankShortName { get; set; }
        [JsonPropertyName("bank_name_th")]
        public string BankNameTh { get; set; }
        [JsonPropertyName("bank_name_en")]
        public string BankNameEn { get; set; }
        [JsonPropertyName("last_upd_date")]
        public string LastUpdDate { get; set; }
    }
}
