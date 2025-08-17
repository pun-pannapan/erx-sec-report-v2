using Erx.Sec.Reports.Domain.Attributes;
using System;

namespace Erx.Sec.Reports.Domain.Models
{
    [ContainerName("token-passphrases")]
    public class TokenPassphrase : IBaseModel
    {
        public string Id { get; set; }

        [PartitionKey]
        public string Passphrase { get; set; }

        public DateTime CreatedDateTime { get; set; }
    }
}
