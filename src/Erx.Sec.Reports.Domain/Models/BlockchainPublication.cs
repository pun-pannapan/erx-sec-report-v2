using Erx.Sec.Reports.Domain.Attributes;
using System;

namespace Erx.Sec.Reports.Domain.Models
{
    [ContainerName("blockchain")]
    public class BlockchainPublication : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string Type { get; set; }
        public string Label { get; set; }
        public string Md5Checksum { get; set; }
        public string Url { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}
