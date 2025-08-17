using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataJsonReportQuery
{
    public class CustomerDataJsonReportQueryResult
    {
        public string Id { get; set; }

        [JsonPropertyName("table_id")]
        public string LicenseNumber { get; set; }

        [JsonPropertyName("intermediary_id")]
        public string DbdNumber { get; set; }

        [JsonPropertyName("report_date")]
        public string ReportDate { get; set; }

        [JsonPropertyName("is_update")]
        public string IsUpdate { get; set; }

        [JsonPropertyName("customer_code")]
        public string CustomerCode { get; set; }

        [JsonPropertyName("customer_code_amlo")]
        public string CustomerCodeAmlo { get; set; }

        [JsonPropertyName("opening_account_date")]
        public string OpeningAccountDate { get; set; }

        [JsonPropertyName("customer_id")]
        public string CustomerIdCard { get; set; }

        [JsonPropertyName("customer_type")]
        public string CustomerType { get; set; }

        [JsonPropertyName("tax_id")]
        public string TaxId { get; set; }

        [JsonPropertyName("name_title")]
        public string Title { get; set; }

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string LastName { get; set; }

        [JsonPropertyName("middle_name")]
        public string MiddleName { get; set; }

        [JsonPropertyName("is_thai_nationality")]
        public string IsThaiNationality { get; set; }

        [JsonPropertyName("nationality")]
        public string Nationality { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("birth_yy")]
        public string DateOfBirth { get; set; }

        [JsonPropertyName("contact_email_address")]
        public string ContactEmailAddress { get; set; }

        #region Bank

        [JsonPropertyName("bank_short_name")]
        public string BankShortName { get; set; }

        [JsonPropertyName("bank_branch_code")]
        public string BankBranchCode { get; set; }

        [JsonPropertyName("bank_account_number")]
        public string BankAccountNumber { get; set; }

        #endregion
    }
}
