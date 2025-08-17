using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationJsonReportQuery
{
    public class IdentificationJsonReportQueryResult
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

        [JsonPropertyName("customer_type")]
        public string CustomerType { get; set; }

        [JsonPropertyName("customer_code")]
        public string CustomerCode { get; set; }

        [JsonPropertyName("customer_code_amlo")]
        public string CustomerCodeAmlo { get; set; }

        [JsonPropertyName("opening_account_date")]
        public string OpeningAccountDate { get; set; }

        [JsonPropertyName("customer_status")]
        public string CustomerStatus { get; set; }

        [JsonPropertyName("is_thai_nationality")]
        public string IsThaiNationality { get; set; }

        [JsonPropertyName("nationality")]
        public string Nationality { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("birth_yy")]
        public string BirthYear { get; set; }

        [JsonPropertyName("education_level")]
        public string EducationLevel { get; set; }

        [JsonPropertyName("occupation")]
        public string Occupation { get; set; }

        [JsonPropertyName("occupation_detail")]
        public string OccupationDetail { get; set; }

        [JsonPropertyName("business_type")]
        public string BusinessType { get; set; }

        [JsonPropertyName("business_type_detail")]
        public string BusinessTypeDetail { get; set; }

        #region Business Contrat

        [JsonPropertyName("workplace")]
        public string ContactWorkplace { get; set; }

        [JsonPropertyName("contact_address_road")]
        public string ContactAddressRoad { get; set; }

        [JsonPropertyName("contact_address_sub_district")]
        public string ContactAddressSubDistrict { get; set; }

        [JsonPropertyName("contact_address_district")]
        public string ContactAddressDistrict { get; set; }

        [JsonPropertyName("contact_address_province")]
        public string ContactAddressProvince { get; set; }

        [JsonPropertyName("contact_address_country")]
        public string ContactAddressCountry { get; set; }

        [JsonPropertyName("contact_email_address")]
        public string ContactEmailAddress { get; set; }

        [JsonPropertyName("contact_phone_number")]
        public string ContactPhoneNumber { get; set; }

        #endregion
        [JsonPropertyName("suitability_test_score")]
        public string SuitabilityTestScore { get; set; }

        [JsonPropertyName("suitability_test_date")]
        public string SuitabilityTestDate { get; set; }

        [JsonPropertyName("opening_service_location_province")]
        public string OpeningServiceLocationProvince { get; set; }

        [JsonPropertyName("opening_service_location_country")]
        public string OpeningServiceLocationCountry { get; set; }

        #region National ID Contract

        [JsonPropertyName("id_address_sub_district")]
        public string NationalIdAddressSubDistrict { get; set; }

        [JsonPropertyName("id_address_district")]
        public string NationalIdAddressDistrict { get; set; }

        [JsonPropertyName("id_address_province")]
        public string NationalIdAddressProvince { get; set; }

        [JsonPropertyName("id_address_country")]
        public string NationalIdAddressCountry { get; set; }

        #endregion
    }
}
