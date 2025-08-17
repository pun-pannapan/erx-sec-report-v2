namespace Erx.Sec.Reports.Infrastructure.Options
{
    public class CdnBlobOptions
    {
        public string ConnectionString { get; set; }
        public string ContainerName { get; set; }
        public bool IsOverwriteByDefault { get; set; }
    }
}
