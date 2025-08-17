namespace Erx.Sec.Reports.Infrastructure.Options
{
    public class TezosPublisherOptions
    {
        public ulong Fee { get; set; }
        public uint GasLimit { get; set; }
        public uint StorageLimit { get; set; }
        public string Source { get; set; }
        public string SignUri { get; set; }
        public string TezosNodeUri { get; set; }
    }
}
