using System.Collections.Generic;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands.CreateWithdrawRecordsCommand
{
    internal class CreateWithdrawRecordsCommandResult
    {
        public int Total { get; set; }
        public int Success { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; set; }
    }
}
