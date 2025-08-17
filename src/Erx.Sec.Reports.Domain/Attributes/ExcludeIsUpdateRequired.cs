using System;

namespace Erx.Sec.Reports.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ExcludeIsUpdateRequired : Attribute
    {
    }
}
