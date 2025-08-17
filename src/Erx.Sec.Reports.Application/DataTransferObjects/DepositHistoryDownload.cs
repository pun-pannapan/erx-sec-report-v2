namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class DepositHistoryDownload
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string Status { get; set; }
    }
}
