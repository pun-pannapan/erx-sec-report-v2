using System;
using System.IO;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.GeneratePdfOutstandingReportCommand
{
    public class GeneratePdfOutstandingReportCommandResult
    {
        public string Email { get; set; }
        public DateTime DateTime { get; set; }
        public Stream Stream { get; set; }
        public string FileName { get; set; }
    }
}
