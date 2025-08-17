namespace Erx.Sec.Reports.Application.Transactions.Queries.TransferHistoryPdfQuery
{
    public class TransferHistoryPdfQueryResult
    {
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
