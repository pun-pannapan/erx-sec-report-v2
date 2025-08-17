using System;

namespace Erx.Sec.Reports.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class ReportFileNameAttribute : Attribute
    {
        public string FileName { get; set; }
        public bool IsMonthly { get; set; }
    }
}
