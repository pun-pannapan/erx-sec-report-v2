namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IRabbitMqService
    {
        void RerunQueue(object message);
    }
}
