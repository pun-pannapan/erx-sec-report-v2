using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IBlockchainPublisher
    {
        Task<string> PublishAsync<T>(T data, int attempt = 0) where T : class;
    }
}
