using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ICsvService
    {
        Task<byte[]> CreateCsvAsync<T>(string delimiter, IEnumerable<T> records, CancellationToken cancellationToken);
    }
}
