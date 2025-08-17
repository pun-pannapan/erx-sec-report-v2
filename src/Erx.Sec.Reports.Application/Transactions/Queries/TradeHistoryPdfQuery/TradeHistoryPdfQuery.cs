using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryPdfQuery
{
    public class TradeHistoryPdfQuery : OktaHttpContextRequest, IRequest<TradeHistoryPdfQueryResult>
    {
        public int InstrumentId { get; set; }
        public string Side { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }

    internal class TradeHistoryPdfQueryHandler : OktaHttpContextRequest, IRequestHandler<TradeHistoryPdfQuery, TradeHistoryPdfQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _exchangeRepository;
        private readonly IFormatter _formatter;
        private readonly IPdfConverter _pdfConverter;
        private readonly IConfiguration _configuration;

        public TradeHistoryPdfQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> exchangeRepository,
            IFormatter formatter,
            IPdfConverter pdfConverter, IConfiguration configuration)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _exchangeRepository = exchangeRepository;
            _formatter = formatter;
            _pdfConverter = pdfConverter;
            _configuration = configuration;
        }

        public async Task<TradeHistoryPdfQueryResult> Handle(TradeHistoryPdfQuery request, CancellationToken cancellationToken)
        {
            var instruments = await _mySqlRepository.GetInstrumentsAsync();
            var instrument = instruments.FirstOrDefault(e => e.InstrumentId == request.InstrumentId);
            var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var accountId = ids[request.OktaId];
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7).AddDays(1);
            var side = string.IsNullOrWhiteSpace(request.Side) ? (Side?)null : Enum.Parse<Side>(request.Side, true);
            var records = await _mySqlRepository.GetTradeHistoryAsync(accountId, fromDateTime, toDateTime,
                instrumentId: instrument?.InstrumentId, side: side);
            var investor = await _exchangeRepository.GetEntityByIdAsync(request.InvestorId);
            var payload = new
            {
                investorId = investor.Id,
                fullName = investor.IsCorporate ? investor.CorporateNameEn : investor.FullName,
                fromDate = request.FromDateTime,
                toDate = request.ToDateTime,
                records =
                    from r in records.Tickets
                    let i = instruments.FirstOrDefault(e => e.InstrumentId == r.InstrumentId)
                    let s = Enum.Parse<Side>(r.Side, true)
                    select new
                    {
                        dateTime = _dateTimeProvider.ConvertTimestampToThaiDateTime(r.TradeTime).ToString("yyyy-MM-dd HH:mm:ss"),
                        pair = $"{i!.Product1Symbol}/{i!.Product2Symbol}",
                        side = s,
                        contractNumber = r.ExecutionId,
                        quantity = $"{_formatter.Decimal(r.Quantity)} {i!.Product1Symbol}",
                        price = _formatter.Decimal(r.Price),
                        fee = _formatter.Decimal(r.Fee),
                        netAmount = s == Side.Buy
                            ? -1 * _formatter.Decimal(r.Price * r.Quantity) - _formatter.Decimal(r.Fee)
                            : _formatter.Decimal(r.Price * r.Quantity) - _formatter.Decimal(r.Fee),
                    }
            };

            await using var stream = await _pdfConverter.GetPdfStreamAsync(_configuration["ReportTemplates:TradeHistory"], payload, headerUrl: _configuration["ReportTemplates:TradeHistoryHeader"]);
            await using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            return new TradeHistoryPdfQueryResult
            {
                ContentType = "application/pdf",
                FileName = $"TradeHistory-{_dateTimeProvider.ThaiTime:yyyyMMddHHmmss}.pdf",
                Bytes = memoryStream.ToArray()
            };
        }
    }
}
