using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryQuery
{
    public class TradeHistoryQuery : OktaHttpContextRequest, IPaginationRequest, IRequest<TradeHistoryQueryResult>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int InstrumentId { get; set; }
        public string Side { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }

    internal class TradeHistoryQueryHandler : IRequestHandler<TradeHistoryQuery, TradeHistoryQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IFormatter _formatter;

        public TradeHistoryQueryHandler(IMySqlRepository mySqlRepository, IDateTimeProvider dateTimeProvider, IFormatter formatter)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _formatter = formatter;
        }

        public async Task<TradeHistoryQueryResult> Handle(TradeHistoryQuery request, CancellationToken cancellationToken)
        {
            var instruments = await _mySqlRepository.GetInstrumentsAsync();
            var instrument = instruments.FirstOrDefault(e => e.InstrumentId == request.InstrumentId);
            var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var accountId = ids[request.OktaId];
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7).AddDays(1);
            var fromRecords = (request.Page - 1) * request.PageSize;
            var side = string.IsNullOrWhiteSpace(request.Side) ? (Side?)null : Enum.Parse<Side>(request.Side, true);
            var records = await _mySqlRepository.GetTradeHistoryAsync(
                accountId, fromDateTime, toDateTime, request.PageSize, fromRecords, instrument?.InstrumentId, side);

            return new TradeHistoryQueryResult
            {
                CurrentPage = request.Page,
                TotalRecords = records.TotalRecords,
                TotalPages = (int)Math.Ceiling(records.TotalRecords / (decimal)request.PageSize),
                Data =
                    (from r in records.Tickets
                     let i = instruments.FirstOrDefault(e => e.InstrumentId == r.InstrumentId)
                     let s = Enum.Parse<Side>(r.Side, true)
                     select new TradeTransaction
                     {
                         Fee = _formatter.Decimal(r.Fee),
                         ContractNumber = r.ExecutionId,
                         Side = s,
                         DateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(r.TradeTime),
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
                     }).ToList()
            };
        }
    }
}
