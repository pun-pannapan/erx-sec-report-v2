namespace Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryPdfQuery
{
    public class WithdrawHistoryPdfQueryResult
    {
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
