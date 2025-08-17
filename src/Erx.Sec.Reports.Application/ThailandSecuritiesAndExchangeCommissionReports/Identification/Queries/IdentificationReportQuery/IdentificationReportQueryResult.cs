using System;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationReportQuery
{
    public class IdentificationReportQueryResult
    {
        public string Id { get; set; }

        [Name("table_id")]
        public string LicenseNumber { get; set; }

        [Name("intermediary_id")]
        public string DbdNumber { get; set; }

        [Name("report_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? ReportDate { get; set; }

        [Name("is_update")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool IsUpdate { get; set; }

        [Name("customer_type")]
        public string CustomerType { get; set; }

        [Name("customer_code")]
        public string CustomerCode { get; set; }

        [Name("customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerCodeAmlo { get; set; }

        [Format("yyyy-MM-dd")]
        [Name("opening_account_date")]
        public DateTime OpeningAccountDate { get; set; }

        [Name("customer_status")]
        public string CustomerStatus { get; set; }

        [Name("is_thai_nationality")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool IsThaiNationality { get; set; }

        [Name("nationality")]
        public string Nationality { get; set; }

        [Name("country")]
        public string Country { get; set; }

        [Name("birth_yy")]
        [Format("yyyy")]
        public DateTime BirthYear { get; set; }

        [Name("education_level")]
        public string EducationLevel { get; set; }

        [Name("occupation")]
        public string Occupation { get; set; }

        [Name("occupation_detail")]
        [TypeConverter(typeof(NullValueConverter))]
        public string OccupationDetail { get; set; }

        [Name("business_type")]
        public string BusinessType { get; set; }

        [Name("business_type_detail")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BusinessTypeDetail { get; set; }

        #region Business Contrat

        [Name("workplace")]
        public string ContactWorkplace { get; set; }

        [Name("contact_address_road")]
        public string ContactAddressRoad { get; set; }

        [Name("contact_address_sub_district")]
        public string ContactAddressSubDistrict { get; set; }

        [Name("contact_address_district")]
        public string ContactAddressDistrict { get; set; }

        [Name("contact_address_province")]
        public string ContactAddressProvince { get; set; }

        [Name("contact_address_country")]
        public string ContactAddressCountry { get; set; }

        [Name("contact_email_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string ContactEmailAddress { get; set; }

        [Name("contact_phone_number")]
        [TypeConverter(typeof(NullValueConverter))]
        public string ContactPhoneNumber { get; set; }

        #endregion
        [Name("suitability_test_score")]
        public string SuitabilityTestScore { get; set; }

        [Name("suitability_test_date")]
        [Format("yyyy-MM-dd")]
        public DateTime SuitabilityTestDate { get; set; }

        [Name("opening_service_location_province")]
        public string OpeningServiceLocationProvince { get; set; }

        [Name("opening_service_location_country")]
        public string OpeningServiceLocationCountry { get; set; }

        #region National ID Contract

        [Name("id_address_sub_district")]
        [TypeConverter(typeof(NullValueConverter))]
        public string NationalIdAddressSubDistrict { get; set; }

        [Name("id_address_district")]
        [TypeConverter(typeof(NullValueConverter))]
        public string NationalIdAddressDistrict { get; set; }

        [Name("id_address_province")]
        [TypeConverter(typeof(NullValueConverter))]
        public string NationalIdAddressProvince { get; set; }

        [Name("id_address_country")]
        public string NationalIdAddressCountry { get; set; }

        #endregion
    }
}
