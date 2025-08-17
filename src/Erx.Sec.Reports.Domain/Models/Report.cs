using System;
using Erx.Sec.Reports.Domain.Attributes;

namespace Erx.Sec.Reports.Domain.Models
{
    public class Report : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string SecReportDate { get; set; }
        public string FileName { get; set; }
        public int TotalRecords { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public TimeSpan Elapsed { get; set; }
    }
}
