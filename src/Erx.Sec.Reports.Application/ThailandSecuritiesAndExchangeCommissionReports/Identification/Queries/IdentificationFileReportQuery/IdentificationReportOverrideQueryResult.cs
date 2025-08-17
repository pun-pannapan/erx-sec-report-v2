using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationReportQuery;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationFileReportQuery
{
    public class IdentificationReportOverrideQueryResult : IdentificationReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
