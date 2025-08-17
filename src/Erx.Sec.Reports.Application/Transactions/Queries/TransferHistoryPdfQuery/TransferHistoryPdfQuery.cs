using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TransferHistoryPdfQuery
{
    public class TransferHistoryPdfQuery : OktaHttpContextRequest, IRequest<TransferHistoryPdfQueryResult>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string State { get; set; }
        public string Type { get; set; }
    }

    internal class TransferHistoryPdfQueryHandler : IRequestHandler<TransferHistoryPdfQuery, TransferHistoryPdfQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _exchangeRepository;
        private readonly IFormatter _formatter;
        private readonly IConfiguration _configuration;
        private readonly IPdfConverter _pdfConverter;

        public TransferHistoryPdfQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> exchangeRepository,
            IFormatter formatter,
            IConfiguration configuration,
            IPdfConverter pdfConverter)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _exchangeRepository = exchangeRepository;
            _formatter = formatter;
            _configuration = configuration;
            _pdfConverter = pdfConverter;
        }

        public async Task<TransferHistoryPdfQueryResult> Handle(TransferHistoryPdfQuery request, CancellationToken cancellationToken)
        {
            var products = await _mySqlRepository.GetProductsAsync();
            var product = products.FirstOrDefault(e => e.Id == request.ProductId);
            var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var accountId = ids[request.OktaId];
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7).AddDays(1);
            var state = string.IsNullOrWhiteSpace(request.State) ? (TransferState?)null : Enum.Parse<TransferState>(request.State, true);
            var type = string.IsNullOrWhiteSpace(request.Type) ? (TransferType?)null : Enum.Parse<TransferType>(request.Type, true);
            var records = await _mySqlRepository.GetTransferHistoryAsync(accountId,
                fromDateTime, toDateTime, assetId: product?.Id, state: state, type: type);

            var senderReceiverIds = records.Tickets
                .Select(e => e.ReceiverUserName)
                .Union(records.Tickets.Select(e => e.SenderUserName))
                .Distinct()
                .ToList();
            var investorQuery = await _exchangeRepository.QueryDefinitionAsync(e => e.Where(f => senderReceiverIds.Contains(f.OktaId)), cancellationToken);
            var investors = investorQuery.ToList();
            var investor = await _exchangeRepository.GetEntityByIdAsync(request.InvestorId);
            var payload = new
            {
                investorId = investor.Id,
                fullName = investor.IsCorporate ? investor.CorporateNameEn : investor.FullName,
                fromDate = request.FromDateTime,
                toDate = request.ToDateTime,
                records =
                    from r in records.Tickets
                    let symbol = products.FirstOrDefault(e => e.Id == r.ProductId)?.Symbol ?? "N/A"
                    let sender = investors.FirstOrDefault(e => e.OktaId == r.SenderUserName)
                    let receiver = investors.FirstOrDefault(e => e.OktaId == r.ReceiverUserName)
                    let transferType = r.ReceiverUserName == request.OktaId ? TransferType.In : TransferType.Out
                    let counterPartyName = transferType == TransferType.In
                        ? sender is null ? "N/A" : sender.IsCorporate ? sender.CorporateNameEn : sender.FullName
                        : receiver is null ? "N/A" : receiver.IsCorporate ? receiver.CorporateNameEn : receiver.FullName
                    select new
                    {
                        Token = symbol,
                        DateTime = _dateTimeProvider.ConvertTimestampToThaiDateTime(r.LastUpdatedTimeInTicks).ToString("yyyy-MM-dd HH:mm:ss"),
                        Type = transferType,
                        TransactionId = r.TransferId,
                        Amount = $"{_formatter.Decimal(transferType == TransferType.In ? r.Amount : r.Amount * -1)} {symbol}",
                        Status = Enum.Parse<TransferState>(r.TransferState, true),
                        SenderReceiver = counterPartyName
                    }
            };

            await using var stream = await _pdfConverter.GetPdfStreamAsync(_configuration["ReportTemplates:TransferHistory"], payload, headerUrl: _configuration["ReportTemplates:TransferHistoryHeader"]);
            await using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            return new TransferHistoryPdfQueryResult
            {
                Bytes = memoryStream.ToArray(),
                ContentType = "application/pdf",
                FileName = $"TransferHistory-{_dateTimeProvider.ThaiTime:yyyyMMddHHmmss}.pdf"
            };
        }
    }
}
