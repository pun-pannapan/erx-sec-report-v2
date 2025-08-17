namespace Erx.Sec.Reports.Application.Operations.Queries.DownloadWithdrawTaxInvoiceQuery
{
    public class DownloadWithdrawTaxInvoiceQueryResult
    {
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
