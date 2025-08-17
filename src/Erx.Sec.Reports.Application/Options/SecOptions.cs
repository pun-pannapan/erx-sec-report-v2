using System.Collections.Generic;

namespace Erx.Sec.Reports.Application.Options
{
    public class SecOptions
    {
        public string LicenseNumber { get; set; }
        public string DbdNumber { get; set; }
        public List<string> Issuers { get; set; }
        public string Endpoint { get; set; }
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public bool IsUploadEnabled { get; set; }
        public bool IsSaveRemarketerOrders { get; set; }
        public int RetryCount { get; set; }
        public int RetryInterval { get; set; }
    }
}
