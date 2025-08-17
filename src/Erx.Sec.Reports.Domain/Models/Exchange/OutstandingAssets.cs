using System.Collections.Generic;
using Erx.Sec.Reports.Domain.Attributes;

namespace Erx.Sec.Reports.Domain.Models.Exchange
{
    [ContainerName("outstanding-assets")]
    public class OutstandingAssets : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string DateTime { get; set; }

        public IEnumerable<Asset> Assets { get; set; }
    }
}
