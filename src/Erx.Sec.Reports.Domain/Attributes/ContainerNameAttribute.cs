using System;

namespace Erx.Sec.Reports.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ContainerNameAttribute : Attribute
    {
        public string Name { get; set; }

        public ContainerNameAttribute(string name)
        {
            Name = name;
        }
    }
}
