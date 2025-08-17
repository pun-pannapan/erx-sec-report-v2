using System;
using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.CsvTypeConverters;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingReportQuery
{
    public class CustomerOutstandingReportQueryResult
    {
        public string Id { get; set; }

        [Name("table_id")]
        public string LicenseNumber { get; set; }

        [Name("intermediary_id")]
        public string DbdNumber { get; set; }

        [Name("report_date")]
        [Format("yyyy-MM-dd")]
        public DateTime? ReportDate { get; set; }

        [TypeConverter(typeof(BooleanConverter))]
        [Name("is_update")]
        public bool IsUpdate { get; set; }

        [Name("customer_type")]
        public string CustomerType { get; set; }

        [Name("customer_code")]
        public string CustomerCode { get; set; }

        [Name("customer_code_amlo")]
        [TypeConverter(typeof(NullValueConverter))]
        public string CustomerCodeAmlo { get; set; }

        [Name("customer_status")]
        public string CustomerStatus { get; set; }

        [Name("is_digital_asset_outstanding")]
        [TypeConverter(typeof(BooleanConverter))]
        public bool IsDigitalAssetOutstanding { get; set; }

        #region Outstanding of Fait Currency

        [Name("fiat_asset_id")]
        [TypeConverter(typeof(NullValueConverter))]
        public string FiatAssetId { get; set; }

        [Name("fiat_quantity")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? FiatQuantity { get; set; }

        #endregion

        #region Outstanding of Digital Asset

        [Name("da_asset_isin")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DaAssetIsin { get; set; }

        [Name("da_asset_id")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DaAssetId { get; set; }

        [Name("da_asset_short_name")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DaAssetShortName { get; set; }

        [Name("da_wallet_address")]
        [TypeConverter(typeof(NullValueConverter))]
        public string DaWalletAddress { get; set; }

        [Name("da_quantity")]
        [Format("F8")]
        [TypeConverter(typeof(NullValueConverter))]
        public decimal? DaQuantity { get; set; }
        #endregion
    }
}
