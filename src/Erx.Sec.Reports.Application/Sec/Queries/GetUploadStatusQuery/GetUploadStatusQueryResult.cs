namespace Erx.Sec.Reports.Application.Sec.Queries.GetUploadStatusQuery
{
    public class GetUploadStatusQueryResult
    {
        public string UploadingId { get; set; }
        public string ReportType { get; set; }
        public string FileName { get; set; }
        public string Status { get; set; }
        public string UploadDatetime { get; set; }
        public string ReportDate { get; set; }
        public int UploadNo { get; set; }
        public bool Overdue { get; set; }
        public bool Unlock { get; set; }
    }
}
