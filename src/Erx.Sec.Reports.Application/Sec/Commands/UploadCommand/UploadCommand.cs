using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Commands.UploadCommand
{
    public class UploadCommand : IRequest<UploadCommandResult>
    {
        public string DateTime { get; set; }
        public bool IsMonthly { get; set; }
        public Stream Stream { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }

    internal class UploadCommandHandler : IRequestHandler<UploadCommand, UploadCommandResult>
    {
        private readonly ISecService _secService;
        private readonly IMediator _mediator;

        public UploadCommandHandler(ISecService secService, IMediator mediator)
        {
            _secService = secService;
            _mediator = mediator;
        }

        public async Task<UploadCommandResult> Handle(UploadCommand request, CancellationToken cancellationToken)
        {
            await using var ms = new MemoryStream();
            var fileName = request.FileName;
            if (request.FileName.EndsWith(".csv"))
            {
                var encrypted = await _mediator.Send(new EncryptCommand.EncryptCommand
                {
                    DateTime = request.DateTime,
                    Stream = request.Stream,
                    FileName = request.FileName,
                    ContentType = request.ContentType,
                    IsMonthly = request.IsMonthly
                }, cancellationToken);
                await encrypted.Stream.CopyToAsync(ms, cancellationToken);
                fileName = encrypted.FileName;
            }
            else
            {
                await request.Stream.CopyToAsync(ms, cancellationToken);
            }

            await _secService.UploadFileAsync(fileName, ms.ToArray());

            return new UploadCommandResult();
        }
    }
}
