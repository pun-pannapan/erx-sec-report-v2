using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookReportQuery;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookFileReportQuery
{
    public class OrderBookReportOverrideQueryResult : OrderBookReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
