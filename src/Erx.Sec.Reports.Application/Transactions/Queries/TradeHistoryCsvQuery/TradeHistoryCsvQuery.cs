using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryCsvQuery
{
    public class TradeHistoryCsvQuery : OktaHttpContextRequest, IRequest<TradeHistoryCsvQueryResult>
    {
        public int InstrumentId { get; set; }
        public string Side { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }

    internal class TradeHistoryCsvQueryHandler : IRequestHandler<TradeHistoryCsvQuery, TradeHistoryCsvQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ICsvService _csvService;
        private readonly IFormatter _formatter;

        public TradeHistoryCsvQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            ICsvService csvService,
            IFormatter formatter)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _csvService = csvService;
            _formatter = formatter;
        }

        public async Task<TradeHistoryCsvQueryResult> Handle(TradeHistoryCsvQuery request, CancellationToken cancellationToken)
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
            var csvRecords =
                from r in records.Tickets
                let i = instruments.FirstOrDefault(e => e.InstrumentId == r.InstrumentId)
                let s = Enum.Parse<Side>(r.Side, true)
                select new TradeTransaction
                {
                    Fee = _formatter.Decimal(r.Fee),
                    ContractNumber = r.ExecutionId,
                    Side = s,
                    DateTime = _dateTimeProvider.ConvertTimestampToThaiDateTime(r.TradeTime),
                    FeeUnit = i!.Product2Symbol,
                    Quantity = _formatter.Decimal(r.Quantity),
                    QuantityUnit = i!.Product1Symbol,
                    Pair = $"{i!.Product1Symbol}/{i!.Product2Symbol}",
                    Price = _formatter.Decimal(r.Price),
                    PriceUnit = i!.Product2Symbol,
                    NetAmountAmount = s == Side.Buy
                        ? -1 * _formatter.Decimal(r.Price * r.Quantity) - _formatter.Decimal(r.Fee)
                        : _formatter.Decimal(r.Price * r.Quantity) - _formatter.Decimal(r.Fee),
                    NetAmountUnit = i!.Product2Symbol
                };

            return new TradeHistoryCsvQueryResult
            {
                Bytes = await _csvService.CreateCsvAsync(",", csvRecords, cancellationToken),
                ContentType = "plain/csv",
                FileName = $"TradeHistory-{_dateTimeProvider.ThaiTime:yyyyMMddHHmmss}.csv"
            };
        }
    }
}
