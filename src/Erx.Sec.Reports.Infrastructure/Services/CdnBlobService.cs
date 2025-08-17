using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class CdnBlobService : ICdnBlobService
    {
        private readonly BlobServiceClient _client;
        private readonly CdnBlobOptions _blobOptions;

        public CdnBlobService(IOptions<CdnBlobOptions> blobOptions)
        {
            _blobOptions = blobOptions.Value;
            _client = new BlobServiceClient(_blobOptions.ConnectionString);
        }

        public async Task<string> UploadAsync(UploadFileRequest request, string containerName = default, bool? isOverWrite = default)
        {
            if (string.IsNullOrWhiteSpace(containerName))
            {
                containerName = _blobOptions.ContainerName;
            }
            var container = _client.GetBlobContainerClient(containerName);
            await container.CreateIfNotExistsAsync();
            var blob = container.GetBlobClient(request.Filename);
            await blob.UploadAsync(request.Content, isOverWrite ?? _blobOptions.IsOverwriteByDefault);
            return blob.Uri.AbsoluteUri;
        }

        public async Task<Stream> CreateBlobAsync(string containerName, string fileName, CancellationToken cancellationToken = default)
        {
            var container = _client.GetBlobContainerClient(containerName);
            await container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            var blob = container.GetBlockBlobClient(fileName);
            return await blob.OpenWriteAsync(true, cancellationToken: cancellationToken);
        }

        public async Task<byte[]> GetBlobAsync(string containerName, string fileName)
        {
            var container = _client.GetBlobContainerClient(containerName);
            await container.CreateIfNotExistsAsync();
            var blob = container.GetBlockBlobClient(fileName);
            var content = await blob.DownloadContentAsync();
            return content?.Value.Content.ToArray();
        }
    }
}
