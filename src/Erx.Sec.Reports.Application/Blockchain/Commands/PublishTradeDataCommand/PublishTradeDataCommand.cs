using Erx.Sec.Reports.Application.Blockchain.Queries.TradeDataQuery;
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

namespace Erx.Sec.Reports.Application.Blockchain.Commands.PublishTradeDataCommand
{
    public class PublishTradeDataCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class PublishTradeDataCommandHandler : IRequestHandler<PublishTradeDataCommand, bool>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _csvReportService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ICdnBlobService _cdnBlobService;
        private readonly ISecRepository<BlockchainPublication> _blockchainRepository;
        private readonly ILogger _logger;

        public PublishTradeDataCommandHandler(
            IMediator mediator,
            IReportService csvReportService,
            IDateTimeProvider dateTimeProvider,
            ICdnBlobService cdnBlobService,
            ISecRepository<BlockchainPublication> blockchainRepository,
            ILogger logger)
        {
            _mediator = mediator;
            _csvReportService = csvReportService;
            _dateTimeProvider = dateTimeProvider;
            _cdnBlobService = cdnBlobService;
            _blockchainRepository = blockchainRepository;
            _logger = logger;
        }

        public async Task<bool> Handle(PublishTradeDataCommand request, CancellationToken cancellationToken)
        {
            var trades = await _mediator.Send(new TradeDataQuery
            {
                DateTime = request.DateTime,
            }, cancellationToken);

            var sw = Stopwatch.StartNew();
            var utcDateTime = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var csv = await _csvReportService.CsvExportWithChecksumAsync(trades);
            var fileName = $"ERX_TradeSnapshot_{utcDateTime.AddHours(7):yyyyMMdd_HHmm}.csv";
            await using var stream = new MemoryStream(csv.Contents);
            var uri = await _cdnBlobService.UploadAsync(new UploadFileRequest
            {
                Filename = $"archives/exchange/{fileName}",
                Content = stream
            }, isOverWrite: true);

            var entity = new BlockchainPublication
            {
                CreatedDateTime = _dateTimeProvider.UtcNow,
                Id = Guid.NewGuid().ToString(),
                Label = $"ERX Trade Snapshot ({utcDateTime:dd MMM yyyy HH:mm:ss.ffffff} +00:00)",
                Md5Checksum = csv.Checksum,
                Type = "Trade",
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
