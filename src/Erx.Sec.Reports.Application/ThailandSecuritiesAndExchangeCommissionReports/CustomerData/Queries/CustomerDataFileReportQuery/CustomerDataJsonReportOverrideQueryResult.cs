using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataReportQuery;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataFileReportQuery
{
    public class CustomerDataJsonReportOverrideQueryResult : CustomerDataReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
