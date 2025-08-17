using System;
using Erx.Sec.Reports.Domain.Attributes;

namespace Erx.Sec.Reports.Domain.Models
{
    public abstract class ReportModelBase : IBaseModel
    {
        [ExcludeIsUpdateRequired]
        public DateTimeOffset CreateDateTime { get; set; }

        [PartitionKey]
        [ExcludeIsUpdateRequired]
        public string SecReportDate { get; set; }

        [ExcludeIsUpdateRequired]
        public string LicenseNumber { get; set; }

        [ExcludeIsUpdateRequired]
        public string DbdNumber { get; set; }

        [ExcludeIsUpdateRequired]
        public string Id { get; set; }
    }
}
