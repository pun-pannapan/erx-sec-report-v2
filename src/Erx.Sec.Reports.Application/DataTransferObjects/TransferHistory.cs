namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class TransferHistory
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string State { get; set; }
        public string Type { get; set; }
    }
}
