using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.EncryptFileCommand
{
    public class EncryptFileCommand : IRequest<EncryptFileCommandResult>
    {
        public string DateTime { get; set; }
        public byte[] Bytes { get; set; }
        public string FileName { get; set; }
        public bool IsMonthly { get; set; }
    }

    internal class EncryptFileCommandHandler : IRequestHandler<EncryptFileCommand, EncryptFileCommandResult>
    {
        private readonly ISecService _secService;

        public EncryptFileCommandHandler(ISecService secService)
        {
            _secService = secService;
        }

        public async Task<EncryptFileCommandResult> Handle(EncryptFileCommand request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            await using var ms = new MemoryStream(request.Bytes);
            var encryptedBytes = await _secService.EncryptAsync(datetime, ms, request.IsMonthly);

            return new EncryptFileCommandResult
            {
                Bytes = encryptedBytes,
                ContentType = "application/octet-stream",
                FileName = $"{request.FileName}.gz.enc"
            };
        }
    }
}
