using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GetTradesByDbQuery
{
    public class GetTradesByDbQuery : IRequest<List<GetTradesByDbQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class GetTradesByDbQueryHandler : IRequestHandler<GetTradesByDbQuery, List<GetTradesByDbQueryResult>>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetTradesByDbQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<GetTradesByDbQueryResult>> Handle(GetTradesByDbQuery request, CancellationToken cancellationToken)
        {
            var utcDatetime = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var trades = (await _mySqlRepository.GetDailyTradesWithOrderAsync(utcDatetime, utcDatetime.AddDays(1))).ToList();
            var result = new List<GetTradesByDbQueryResult>();
            foreach (var trade in trades)
            {
                var t = result.FirstOrDefault(e => e.TradeId == trade.TradeId);
                if (t is null)
                {
                    t = new GetTradesByDbQueryResult
                    {
                        TradeId = trade.TradeId,
                        InstrumentId = trade.InstrumentId,
                        Value = trade.Value,
                        Quantity = trade.Quantity,
                        Price = trade.Price,
                        TradeTime = trade.TradeDateTime
                    };

                    result.Add(t);
                }

                switch (trade.Side)
                {
                    case Side.Sell:
                        t.SellerOrder = new GetTradesByDbQueryResultOrder
                        {
                            Fee = trade.Fee,
                            FeeProductId = trade.FeeProductId,
                            OrderId = trade.OrderId,
                            AccountId = trade.AccountId,
                            OrderDateTime = trade.OrderReceiveDateTime
                        };
                        break;
                    case Side.Buy:
                        t.BuyerOrder = new GetTradesByDbQueryResultOrder
                        {
                            Fee = trade.Fee,
                            FeeProductId = trade.FeeProductId,
                            OrderId = trade.OrderId,
                            AccountId = trade.AccountId,
                            OrderDateTime = trade.OrderReceiveDateTime
                        };
                        break;
                }
            }

            result = result
                .Where(e => e.BuyerOrder is not null && e.SellerOrder is not null)
                .OrderByDescending(e => e.TradeId)
                .ToList();

            return result;
        }
    }
}
