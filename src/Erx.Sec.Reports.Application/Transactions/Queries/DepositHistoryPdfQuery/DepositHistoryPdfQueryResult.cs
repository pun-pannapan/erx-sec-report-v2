namespace Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryPdfQuery
{
    public class DepositHistoryPdfQueryResult
    {
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
