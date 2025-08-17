using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using Serilog;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Blockchain.Commands.PublishBlockchainCommand
{
    public class PublishBlockchainCommand : IRequest<bool>
    {
        public string Label { get; set; }
        public string Uri { get; set; }
        public string Checksum { get; set; }
    }

    internal class PublishBlockchainCommandHandler : IRequestHandler<PublishBlockchainCommand, bool>
    {
        private readonly ILogger _logger;
        private readonly IBlockchainPublisher _blockchainPublisher;

        public PublishBlockchainCommandHandler(
            ILogger logger,
            IBlockchainPublisher blockchainPublisher)
        {
            _logger = logger;
            _blockchainPublisher = blockchainPublisher;
        }

        public async Task<bool> Handle(PublishBlockchainCommand request, CancellationToken cancellationToken)
        {
            var hash = await _blockchainPublisher.PublishAsync(new
            {
                label = request.Label,
                uri = request.Uri,
                checksum = request.Checksum
            });

            if (string.IsNullOrWhiteSpace(hash))
            {
                _logger.Warning("Blockchain publication failed (no operation hash) {Uri}, {Checksum}", request.Uri, request.Checksum);
            }
            else
            {
                _logger.Information("Blockchain publication success {Hash}, {Uri}, {Checksum}", hash, request.Uri, request.Checksum);
            }

            return true;
        }
    }
}
