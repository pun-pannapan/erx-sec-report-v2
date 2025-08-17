using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class MasterBankBranch
    {
        [JsonPropertyName("bank_code")]
        public string BankCode { get; set; }
        [JsonPropertyName("bank_branch_code")]
        public string BankBranchCode { get; set; }
        [JsonPropertyName("bank_branch_name_en")]
        public string BankBranchNameEn { get; set; }
        [JsonPropertyName("bank_branch_name_th")]
        public string BankBranchNameTh { get; set; }
        [JsonPropertyName("last_upd_date")]
        public string LastUpdDate { get; set; }
    }
}
