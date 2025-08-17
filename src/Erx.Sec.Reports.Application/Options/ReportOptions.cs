namespace Erx.Sec.Reports.Application.Options
{
    public class ReportOptions
    {
        public string ConnectionString { get; set; }
        public string QueueName { get; set; }
        public string ContainerName { get; set; }
        public bool IsEnabled { get; set; }
    }
}
