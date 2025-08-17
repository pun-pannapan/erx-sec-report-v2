namespace Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryPdfQuery
{
    public class TradeHistoryPdfQueryResult
    {
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
