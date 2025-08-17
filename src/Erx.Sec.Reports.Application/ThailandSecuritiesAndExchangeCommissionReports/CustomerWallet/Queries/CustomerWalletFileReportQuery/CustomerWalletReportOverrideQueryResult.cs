using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletReportQuery;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletFileReportQuery
{
    public class CustomerWalletReportOverrideQueryResult : CustomerWalletReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
