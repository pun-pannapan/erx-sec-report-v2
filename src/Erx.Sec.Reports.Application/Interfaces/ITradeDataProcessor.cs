using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ITradeDataProcessor<in T>
    {
        Task ProcessAsync(T message);
        bool IsValidMessage(T message);
    }
}
