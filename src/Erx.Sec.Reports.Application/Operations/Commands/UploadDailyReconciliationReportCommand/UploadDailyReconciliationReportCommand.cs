using CsvHelper;
using CsvHelper.Configuration;
using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Operations.Queries.DailyCashReconciliationReportQuery;
using Erx.Sec.Reports.Application.Operations.Queries.DailyReconciliationReportBySymbolQuery;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX.Axis.Data;
using MediatR;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.UploadDailyReconciliationReportCommand
{
    public class UploadDailyReconciliationReportCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class UploadDailyReconciliationReportCommandHandler : IRequestHandler<UploadDailyReconciliationReportCommand, bool>
    {
        private readonly IMediator _mediator;
        private readonly IBlobService _blobService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IMySqlRepository _repository;

        public UploadDailyReconciliationReportCommandHandler(
            IMediator mediator,
            IBlobService blobService,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> investorRepository,
            IMySqlRepository repository)
        {
            _mediator = mediator;
            _blobService = blobService;
            _dateTimeProvider = dateTimeProvider;
            _investorRepository = investorRepository;
            _repository = repository;
        }

        public async Task<bool> Handle(UploadDailyReconciliationReportCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                Encoding = Encoding.UTF8,
                IgnoreReferences = true
            };

            var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                f.AccountOpenedDate != null &&
                f.AccountClosedDate == null &&
                f.RejectReason == null &&
                !f.IsRejectEmailSent), cancellationToken);
            var investors = query.Where(e => e.Approve2 == null || (e.Approve2 != null && e.Approve2.ApproveStatus != ApproveStatus.Rejected)).ToList();

            var cashReconciliationReport = await _mediator.Send(new DailyCashReconciliationReportQuery
            {
                DateTime = request.DateTime,
                Investors = investors
            }, cancellationToken);

            await UploadReportAsync(config, cashReconciliationReport, $"DailyCashReconciliationReport_{datetime:yyyyMMdd}.csv", cancellationToken);

            var products = await _repository.GetProductsAsync();
            products = products.Where(e => e.ProductType == ProductType.CryptoCurrency).ToList();
            foreach (var product in products)
            {
                var tokenReconciliationReport = await _mediator.Send(new DailyReconciliationReportBySymbolQuery
                {
                    DateTime = request.DateTime,
                    Symbol = product.Symbol,
                    Investors = investors
                }, cancellationToken);

                await UploadReportAsync(config, tokenReconciliationReport,
                    $"DailyTokenReconciliationReport_{product.Symbol.Replace("/", "-")}_{datetime:yyyyMMdd}.csv",
                    cancellationToken);
            }

            return true;
        }

        private async Task UploadReportAsync(CsvConfiguration config, IEnumerable<object> results, string fileName, CancellationToken cancellationToken)
        {
            await using var csvStream = new MemoryStream();
            await using var stream = new StreamWriter(csvStream);
            await using var csvWriter = new CsvWriter(stream, config);

            await csvWriter.WriteRecordsAsync(results, cancellationToken);
            await csvWriter.FlushAsync();
            await stream.FlushAsync();
            csvStream.Position = 0;

            var uploadRequest = new UploadFileRequest
            {
                Content = csvStream,
                Filename = fileName
            };

            await _blobService.UploadAsync(uploadRequest, isOverWrite: true);
        }
    }
}
