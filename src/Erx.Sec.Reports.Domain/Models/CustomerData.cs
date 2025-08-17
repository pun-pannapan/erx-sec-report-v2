using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;
using Erx.Sec.Reports.Domain.Models.Exchange;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Domain.Models
{
    [ReportFileName(FileName = "DA_CusData_{dbd}_{datetime}", IsMonthly = true)]
    public class CustomerData : ReportModelBase
    {
        [Required]
        [Name("report_date")]
        [Format("yyyy-MM-dd")]
        [ExcludeIsUpdateRequired]
        public DateTime? ReportDate { get; set; }

        [Required]
        [Name("is_update")]
        [TypeConverter(typeof(BooleanConverter))]
        [ExcludeIsUpdateRequired]
        public bool IsUpdate { get; set; }

        [Required]
        [Name("customer_code")]
        [RegularExpression("^[0-9A-Za-z]{1,64}$")]
        public string CustomerCode { get; set; }

        [Name("customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerCodeAmlo { get; set; }

        [Required]
        [Name("opening_account_date")]
        [Format("yyyy-MM-dd")]
        public DateTime OpeningAccountDate { get; set; }

        [Required]
        [Name("customer_id")]
        [TypeConverter(typeof(EnumerableConverter))]
        public IEnumerable<string> CustomerIdCard { get; set; }

        [Required]
        [MaxLength(2)]
        [Name("customer_type")]
        public string CustomerType { get; set; }

        [MaxLength(13)]
        [Name("tax_id")]
        [TypeConverter(typeof(EnumerableConverter))]
        public string TaxId { get; set; }

        [Required]
        [Name("name_title")]
        public string Title { get; set; }

        [JsonIgnore]
        [Name("first_name")]
        public string FirstName => $"{FirstNameTh};{FirstNameEn}";

        [JsonIgnore]
        [Name("last_name")]
        public string LastName => $"{LastNameTh};{LastNameEn}";

        [JsonIgnore]
        [Name("middle_name")]
        public string MiddleName => $"{MiddleNameTh};{MiddleNameEn}";

        private string _firstNameTh;
        private string _firstNameEn;

        [Ignore]
        public string FirstNameTh
        {
            get => string.IsNullOrEmpty(_firstNameTh) ? "-" : _firstNameTh;
            set => _firstNameTh = value;
        }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string FirstNameEn
        {
            get => string.IsNullOrEmpty(_firstNameEn) ? "-" : _firstNameEn;
            set => _firstNameEn = value;
        }

        private string _middleNameTh;
        private string _middleNameEn;

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string MiddleNameTh
        {
            get => string.IsNullOrEmpty(_middleNameTh) ? "-" : _middleNameTh;
            set => _middleNameTh = value;
        }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string MiddleNameEn
        {
            get => string.IsNullOrEmpty(_middleNameEn) ? "-" : _middleNameEn;
            set => _middleNameEn = value;
        }

        private string _lastNameTh;
        private string _lastNameEn;

        [Ignore]
        public string LastNameTh
        {
            get => string.IsNullOrEmpty(_lastNameTh) ? "-" : _lastNameTh;
            set => _lastNameTh = value;
        }

        [Ignore]
        public string LastNameEn
        {
            get => string.IsNullOrEmpty(_lastNameEn) ? "-" : _lastNameEn;
            set => _lastNameEn = value;
        }

        [Required]
        [Name("is_thai_nationality")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool IsThaiNationality { get; set; }

        [Required]
        [Name("nationality")]
        public string Nationality { get; set; }

        [Required]
        [Name("country")]
        public string Country { get; set; }

        [Required]
        [Name("birth_yy")]
        [Format("yyyy")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Name("contact_email_address")]
        public string ContactEmailAddress { get; set; }

        #region Bank

        [Name("bank_short_name")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BankShortName { get; set; }

        [Name("bank_branch_code")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BankBranchCode { get; set; }

        [Name("bank_account_number")]
        [TypeConverter(typeof(NullValueConverter))]
        public string BankAccountNumber { get; set; }

        #endregion

        [Ignore]
        [ExcludeIsUpdateRequired]
        public Investor Investor { get; set; }

        [Ignore]
        [ExcludeIsUpdateRequired]
        public DateTime LastUpdateDateTime { get; set; }
    }
}
