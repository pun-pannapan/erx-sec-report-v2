using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawReportQuery;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawFileReportQuery
{
    public class DepositTransferWithdrawReportOverrideQueryResult : DepositTransferWithdrawReportQueryResult
    {
        [Ignore]
        public new string Id { get; set; }
    }
}
