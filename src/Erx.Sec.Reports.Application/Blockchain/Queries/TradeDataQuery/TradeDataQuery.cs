using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Blockchain.Queries.TradeDataQuery
{
    public class TradeDataQuery : IRequest<List<TradeDataQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class TradeDataQueryHandler : IRequestHandler<TradeDataQuery, List<TradeDataQueryResult>>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;

        public TradeDataQueryHandler(
            IDateTimeProvider dateTimeProvider,
            IMySqlRepository mySqlRepository,
            IExchangeRepository<Investor> investorRepository)
        {
            _dateTimeProvider = dateTimeProvider;
            _mySqlRepository = mySqlRepository;
            _investorRepository = investorRepository;
        }

        public async Task<List<TradeDataQueryResult>> Handle(TradeDataQuery request, CancellationToken cancellationToken)
        {
            var utcDateTime = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var trades = (await _mySqlRepository.GetDailyTradesAsync(utcDateTime, utcDateTime.AddDays(1)))
                .Where(e => e.Side == Side.Buy)
                .OrderByDescending(e => e.TradeId)
                .ToList();
            var accountDictionary = await _mySqlRepository.GetAccountNamesDictionaryAsync();
            var instruments = await _mySqlRepository.GetInstrumentsAsync();
            var oktaIds = trades.Select(e => e.AccountId)
                .Union(trades.Select(e => e.CounterPartyAccountId))
                .Distinct()
                .Where(e => accountDictionary.ContainsKey(e))
                .Select(e => accountDictionary[e])
                .ToList();
            var investors = (await _investorRepository.QueryDefinitionAsync(e => e.Where(f => oktaIds.Contains(f.OktaId)), cancellationToken)).ToList();

            Investor GetInvestor(int accountId) =>
                accountDictionary.TryGetValue(accountId, out var oktaId)
                    ? investors.FirstOrDefault(e => e.OktaId == oktaId)
                    : default;

            var results =
                (from t in trades
                 let i = instruments.FirstOrDefault(e => e.InstrumentId == t.InstrumentId)
                 let product1 = i is null ? "N/A" : i.Product1Symbol
                 let product2 = i is null ? "N/A" : i.Product2Symbol
                 let buyer = t.Side == Side.Buy ? GetInvestor(t.AccountId) : GetInvestor(t.CounterPartyAccountId)
                 let seller = t.Side == Side.Buy ? GetInvestor(t.CounterPartyAccountId) : GetInvestor(t.AccountId)
                 where buyer is not null && seller is not null
                 select new TradeDataQueryResult
                 {
                     Timestamp = t.TradeDateTime.ToString("dd MMM yyyy HH:mm:ss.ffffff +00:00"),
                     TimestampTick = t.TradeDateTime.Ticks,
                     InstrumentId = i is null ? "N/A" : $"{i.Symbol}",
                     Product1 = $"{t.Quantity:F8} {product1}",
                     Product2 = $"{t.Value:F8} {product2}",
                     TradeId = t.TradeId.ToString(),
                     BuySideInvestorId = Uuid.Parse(buyer.Id).ToGuid().ToString("N"),
                     SellSideInvestorId = Uuid.Parse(seller.Id).ToGuid().ToString("N")
                 }).ToList();

            return results;
        }
    }
}
