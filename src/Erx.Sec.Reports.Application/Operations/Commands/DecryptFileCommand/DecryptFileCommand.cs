using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.DecryptFileCommand
{
    public class DecryptFileCommand : IRequest<DecryptFileCommandResult>
    {
        public string DateTime { get; set; }
        public byte[] Bytes { get; set; }
        public string FileName { get; set; }
        public bool IsMonthly { get; set; }
    }

    internal class DecryptFileCommandHandler : IRequestHandler<DecryptFileCommand, DecryptFileCommandResult>
    {
        private readonly ISecService _secService;

        public DecryptFileCommandHandler(ISecService secService)
        {
            _secService = secService;
        }

        public async Task<DecryptFileCommandResult> Handle(DecryptFileCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
                await using var ms = new MemoryStream(request.Bytes);
                var decryptedBytes = await _secService.DecryptAsync(datetime, ms, request.IsMonthly);
                var fileName = request.FileName.Replace(".gz.enc", string.Empty);
                return new DecryptFileCommandResult
                {
                    ContentType = "application/octet-stream",
                    FileName = fileName,
                    Bytes = decryptedBytes
                };
            }
            catch (CryptographicException e)
            {
                throw new ArgumentException("Date does not match, please select the correct date for this file", e);
            }
        }
    }
}
