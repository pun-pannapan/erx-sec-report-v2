using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand
{
    public class UploadFileCommand : IRequest
    {
        public string FileName { get; set; }
        public byte[] Bytes { get; set; }
    }

    internal class UploadFileCommandHandler : AsyncRequestHandler<UploadFileCommand>
    {
        private readonly ISecService _secService;
        private readonly IMediator _mediator;

        public UploadFileCommandHandler(ISecService secService, IMediator mediator)
        {
            _secService = secService;
            _mediator = mediator;
        }

        protected override async Task Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            if (request.FileName.EndsWith(".csv.gz.enc", StringComparison.InvariantCultureIgnoreCase))
            {
                await _secService.UploadFileAsync(request.FileName, request.Bytes);
                return;
            }

            var x = request.FileName.LastIndexOf("_", StringComparison.InvariantCultureIgnoreCase) + 1;
            var y = request.FileName[x..];
            var z = y.IndexOf(".", StringComparison.InvariantCultureIgnoreCase);
            var date = y[..z];

            var datetime =
                DateTime.TryParseExact(date, "yyyyMMdd", null, DateTimeStyles.AssumeUniversal, out var dt)
                    ? dt
                    : DateTime.TryParseExact(date, "yyyyMM", null, DateTimeStyles.AssumeUniversal, out var dt2)
                        ? dt2
                        : DateTime.MinValue;

            if (datetime == DateTime.MinValue)
            {
                return;
            }

            var encrypted = await _mediator.Send(new EncryptFileCommand.EncryptFileCommand
            {
                Bytes = request.Bytes,
                DateTime = datetime.ToString("yyyy-MM-dd"),
                FileName = request.FileName
            }, cancellationToken);

            await _secService.UploadFileAsync(encrypted.FileName, encrypted.Bytes);
        }
    }
}
