namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class TransferHistoryDownload
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string State { get; set; }
        public string Type { get; set; }
    }
}
