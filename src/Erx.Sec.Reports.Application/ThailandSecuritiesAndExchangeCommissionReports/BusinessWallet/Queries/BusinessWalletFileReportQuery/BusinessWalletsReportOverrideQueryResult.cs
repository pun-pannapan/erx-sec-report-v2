using CsvHelper.Configuration.Attributes;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletFileReportQuery
{
    public class BusinessWalletsReportOverrideQueryResult : BusinessWalletsReportQuery.BusinessWalletsReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
