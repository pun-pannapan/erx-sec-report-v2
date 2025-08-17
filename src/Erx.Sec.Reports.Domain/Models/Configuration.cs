using Erx.Sec.Reports.Domain.Attributes;

namespace Erx.Sec.Reports.Domain.Models
{
    public class Configuration : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string Type { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
    }
}
