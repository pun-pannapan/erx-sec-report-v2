using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Commands.DecryptCommand
{
    public class DecryptCommand : IRequest<DecryptCommandResult>
    {
        public string DateTime { get; set; }
        public bool IsMonthly { get; set; }
        public Stream Stream { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }

    internal class DecryptCommandHandler : IRequestHandler<DecryptCommand, DecryptCommandResult>
    {
        private readonly ISecService _secService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public DecryptCommandHandler(ISecService secService, IDateTimeProvider dateTimeProvider)
        {
            _secService = secService;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<DecryptCommandResult> Handle(DecryptCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var decryptedBytes = await _secService.DecryptAsync(datetime, request.Stream, request.IsMonthly);

            return new DecryptCommandResult
            {
                ContentType = "text/csv",
                FileName = request.FileName.Replace(".gz.enc", string.Empty),
                Stream = new MemoryStream(decryptedBytes)
            };
        }
    }
}
