using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataReportQuery
{
    public class CustomerDataReportQueryResult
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
        [TypeConverter(typeof(BooleanConverter))]
        public bool IsUpdate { get; set; }

        [Name("customer_code")]
        [RegularExpression("^[0-9A-Za-z]{1,64}$")]
        public string CustomerCode { get; set; }

        [Name("customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerCodeAmlo { get; set; }

        [Name("opening_account_date")]
        [Format("yyyy-MM-dd")]
        public DateTime OpeningAccountDate { get; set; }

        [Name("customer_id")]
        [TypeConverter(typeof(EnumerableConverter))]
        public IEnumerable<string> CustomerIdCard { get; set; }

        [Name("customer_type")]
        public string CustomerType { get; set; }

        [Name("tax_id")]
        [TypeConverter(typeof(EnumerableConverter))]
        public string TaxId { get; set; }

        [Name("name_title")]
        public string Title { get; set; }

        [Name("first_name")]
        public string FirstName => $"{FirstNameTh};{FirstNameEn}";

        [Name("last_name")]
        public string LastName => $"{LastNameTh};{LastNameEn}";

        [Name("middle_name")]
        public string MiddleName => $"{MiddleNameTh};{MiddleNameEn}";

        [Ignore]
        public string FirstNameTh { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string FirstNameEn { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string MiddleNameTh { get; set; }

        [Ignore]
        [TypeConverter(typeof(NullValueConverter))]
        public string MiddleNameEn { get; set; }

        [Ignore]
        public string LastNameTh { get; set; }

        [Ignore]
        public string LastNameEn { get; set; }

        [Name("is_thai_nationality")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool IsThaiNationality { get; set; }

        [Name("nationality")]
        public string Nationality { get; set; }

        [Name("country")]
        public string Country { get; set; }

        [Name("birth_yy")]
        [Format("yyyy")]
        public DateTime DateOfBirth { get; set; }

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
    }
}
