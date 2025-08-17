using System;
using System.ComponentModel.DataAnnotations;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;
using Erx.Sec.Reports.Domain.Models.Exchange;

namespace Erx.Sec.Reports.Domain.Models
{

    [ReportFileName(FileName = "DA_Identification_{dbd}_{datetime}", IsMonthly = true)]
    public class Identification : ReportModelBase
    {
        [Required]
        [Name("report_date")]
        [Format("yyyy-MM-dd")]
        [ExcludeIsUpdateRequired]
        public DateTime? ReportDate { get; set; }

        [Required]
        [Name("is_update")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        [ExcludeIsUpdateRequired]
        public bool IsUpdate { get; set; }

        [Required]
        [MaxLength(2)]
        [Name("customer_type")]
        public string CustomerType { get; set; }

        [Required]
        [Name("customer_code")]
        public string CustomerCode { get; set; }

        [Name("customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerCodeAmlo { get; set; }

        [Required]
        [Format("yyyy-MM-dd")]
        [Name("opening_account_date")]
        public DateTime OpeningAccountDate { get; set; }

        [Required]
        [Name("customer_status")]
        public string CustomerStatus { get; set; }

        [Required]
        [Name("is_thai_nationality")]
        [TypeConverter(typeof(NullableBooleanConverter))]
        public bool IsThaiNationality { get; set; }

        [Required]
        [Name("nationality")]
        [MaxLength(10)]
        public string Nationality { get; set; }

        [Required]
        [Name("country")]
        [MaxLength(10)]
        public string Country { get; set; }

        [Required]
        [Name("birth_yy")]
        [Format("yyyy")]
        public DateTime BirthYear { get; set; }

        [Required]
        [MaxLength(2)]
        [Name("education_level")]
        public string EducationLevel { get; set; }

        [Required]
        [MaxLength(3)]
        [Name("occupation")]
        public string Occupation { get; set; }

        [Name("occupation_detail")]
        [TypeConverter(typeof(NullValueConverter))]
        public string OccupationDetail { get; set; }

        [Required]
        [MaxLength(3)]
        [Name("business_type")]
        public string BusinessType { get; set; }

        [Name("business_type_detail")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BusinessTypeDetail { get; set; }

        #region Business Contrat

        [Required]
        [Name("workplace")]
        public string ContactWorkplace { get; set; }

        [Required]
        [Name("contact_address_road")]
        public string ContactAddressRoad { get; set; }

        [Required]
        [Name("contact_address_sub_district")]
        //[MaxLength(10)]
        public string ContactAddressSubDistrict { get; set; }

        [Required]
        [Name("contact_address_district")]
        //[MaxLength(10)]
        public string ContactAddressDistrict { get; set; }

        [Required]
        [Name("contact_address_province")]
        //[MaxLength(10)]
        public string ContactAddressProvince { get; set; }

        [Required]
        [Name("contact_address_country")]
        [MaxLength(10)]
        public string ContactAddressCountry { get; set; }

        [Name("contact_email_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string ContactEmailAddress { get; set; }

        [Required]
        [Name("contact_phone_number")]
        [TypeConverter(typeof(NullValueConverter))]
        public string ContactPhoneNumber { get; set; }

        #endregion
        [Required]
        [Name("suitability_test_score")]
        public string SuitabilityTestScore { get; set; }

        [Required]
        [Name("suitability_test_date")]
        [Format("yyyy-MM-dd")]
        public DateTime SuitabilityTestDate { get; set; }

        [Required]
        [Name("opening_service_location_province")]
        [MaxLength(10)]
        public string OpeningServiceLocationProvince { get; set; }

        [Required]
        [Name("opening_service_location_country")]
        [MaxLength(10)]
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

        [Required]
        [Name("id_address_country")]
        [MaxLength(10)]
        public string NationalIdAddressCountry { get; set; }

        #endregion

        [Ignore]
        [ExcludeIsUpdateRequired]
        public Investor Investor { get; set; }

        [Ignore]
        [ExcludeIsUpdateRequired]
        public DateTime LastUpdateDateTime { get; set; }
    }
}
