using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingReportQuery;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingFileReportQuery
{
    public class CustomerOutstandingReportOverrideQueryResult : CustomerOutstandingReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
