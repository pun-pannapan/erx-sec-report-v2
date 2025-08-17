using Erx.Sec.Reports.Application.Blockchain.Queries.CaptableQuery;
using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using Serilog;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Blockchain.Commands.PublishCaptableCommand
{
    public class PublishCaptableCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class PublishCaptableCommandHandler : IRequestHandler<PublishCaptableCommand, bool>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecRepository<BlockchainPublication> _blockchainRepository;
        private readonly IReportService _csvReportService;
        private readonly IMediator _mediator;
        private readonly ILogger _logger;
        private readonly ICdnBlobService _cdnBlobService;

        public PublishCaptableCommandHandler(
            IDateTimeProvider dateTimeProvider,
            ISecRepository<BlockchainPublication> blockchainRepository,
            IReportService csvReportService,
            IMediator mediator,
            ILogger logger,
            ICdnBlobService cdnBlobService)
        {
            _dateTimeProvider = dateTimeProvider;
            _blockchainRepository = blockchainRepository;
            _csvReportService = csvReportService;
            _mediator = mediator;
            _logger = logger;
            _cdnBlobService = cdnBlobService;
        }

        public async Task<bool> Handle(PublishCaptableCommand request, CancellationToken cancellationToken)
        {
            var captable = await _mediator.Send(new CaptableQuery { DateTime = request.DateTime }, cancellationToken);
            var sw = Stopwatch.StartNew();
            var utcDateTime = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var csv = await _csvReportService.CsvExportWithChecksumAsync(captable);
            var fileName = $"ERX_CapTable_{utcDateTime.AddHours(7):yyyyMMdd_HHmm}.csv";
            await using var stream = new MemoryStream(csv.Contents);
            var uri = await _cdnBlobService.UploadAsync(new UploadFileRequest
            {
                Filename = $"archives/exchange/{fileName}",
                Content = stream
            });
            var entity = new BlockchainPublication
            {
                CreatedDateTime = _dateTimeProvider.UtcNow,
                Id = Guid.NewGuid().ToString(),
                Label = $"ERX Cap Table Snapshot ({utcDateTime:dd MMM yyyy HH:mm:ss.ffffff} +00:00)",
                Md5Checksum = csv.Checksum,
                Type = "CapTable",
                Url = uri
            };
            await _blockchainRepository.CreateEntityAsync(entity);
            _logger.Information("Export, Upload, Save - {Uri}, {Elapsed}", uri, sw.Elapsed);

            await _mediator.Send(new PublishBlockchainCommand.PublishBlockchainCommand
            {
                Label = entity.Label,
                Uri = entity.Url,
                Checksum = entity.Md5Checksum
            }, cancellationToken);

            return true;
        }
    }
}
