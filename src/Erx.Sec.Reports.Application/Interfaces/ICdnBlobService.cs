using Erx.Sec.Reports.Application.DataTransferObjects;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ICdnBlobService
    {
        Task<string> UploadAsync(UploadFileRequest request, string containerName = default, bool? isOverWrite = default);
        Task<Stream> CreateBlobAsync(string containerName, string fileName, CancellationToken cancellationToken = default);
        Task<byte[]> GetBlobAsync(string containerName, string fileName);
    }
}
