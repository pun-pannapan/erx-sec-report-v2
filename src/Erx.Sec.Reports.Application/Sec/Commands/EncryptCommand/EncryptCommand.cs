using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Commands.EncryptCommand
{
    public class EncryptCommand : IRequest<EncryptCommandResult>
    {
        public string DateTime { get; set; }
        public Stream Stream { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public bool IsMonthly { get; set; }
    }

    internal class EncryptCommandHandler : IRequestHandler<EncryptCommand, EncryptCommandResult>
    {
        private readonly ISecService _secService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public EncryptCommandHandler(ISecService secService, IDateTimeProvider dateTimeProvider)
        {
            _secService = secService;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<EncryptCommandResult> Handle(EncryptCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var encryptedBytes = await _secService.EncryptAsync(datetime, request.Stream, request.IsMonthly);

            return new EncryptCommandResult
            {
                ContentType = "application/octet-stream",
                FileName = $"{request.FileName}.gz.enc",
                Stream = new MemoryStream(encryptedBytes)
            };
        }
    }
}
