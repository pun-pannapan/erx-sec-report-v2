using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookReportQuery;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookFileReportQuery
{
    public class TradeBookReportOverrideQueryResult : TradeBookReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
