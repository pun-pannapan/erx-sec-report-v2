namespace Erx.Sec.Reports.Infrastructure.DataTransferObjects
{
    public class GenerateReportRequest
    {
        public string ReportName { get; set; }
        public string DateTime { get; set; }
        public bool IsOverwrite { get; set; }
        public string InvestorId { get; set; }
    }
}
