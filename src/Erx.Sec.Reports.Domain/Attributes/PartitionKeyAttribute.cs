using System;

namespace Erx.Sec.Reports.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class PartitionKeyAttribute : Attribute
    {
        public bool IsCaseSensitive { get; set; }

        public PartitionKeyAttribute(bool isCaseSensitive = false)
        {
            IsCaseSensitive = isCaseSensitive;
        }
    }
}
