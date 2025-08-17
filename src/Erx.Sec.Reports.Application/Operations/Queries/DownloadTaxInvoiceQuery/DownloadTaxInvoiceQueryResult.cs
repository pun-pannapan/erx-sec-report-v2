namespace Erx.Sec.Reports.Application.Operations.Queries.DownloadTaxInvoiceQuery
{
    public class DownloadTaxInvoiceQueryResult
    {
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
