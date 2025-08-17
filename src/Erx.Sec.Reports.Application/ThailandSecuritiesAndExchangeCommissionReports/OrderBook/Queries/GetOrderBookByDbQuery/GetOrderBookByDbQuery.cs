using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using Erx.Sec.Reports.Domain.Models.MySql;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.GetOrderBookByDbQuery
{
    public class GetOrderBookByDbQuery : IRequest<GetOrderBookByDbQueryResult>
    {
        public string DateTime { get; set; }
    }

    internal class GetOrderBookByDbQueryHandler : IRequestHandler<GetOrderBookByDbQuery, GetOrderBookByDbQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecMapper _secMapper;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly ISecRepository<OrderData> _orderDataRepository;
        private readonly SecOptions _secOptions;

        public GetOrderBookByDbQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            ISecMapper secMapper,
            IOptions<SecOptions> secOptions,
            IExchangeRepository<Investor> investorRepository,
            ISecRepository<OrderData> orderDataRepository)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _secMapper = secMapper;
            _investorRepository = investorRepository;
            _orderDataRepository = orderDataRepository;
            _secOptions = secOptions.Value;
        }

        public async Task<GetOrderBookByDbQueryResult> Handle(GetOrderBookByDbQuery request, CancellationToken cancellationToken)
        {
            var utcDateTime = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var orders = (await _mySqlRepository.GetOrderStatesAsync(utcDateTime, utcDateTime.AddDays(1))).ToList();
            var instruments = await _mySqlRepository.GetInstrumentsAsync();
            var accountDictionary = await _mySqlRepository.GetAccountNamesDictionaryAsync();
            var oktaIds = orders.Select(e => e.AccountId)
                .Distinct()
                .Where(e => accountDictionary.ContainsKey(e))
                .Select(e => accountDictionary[e])
                .ToList();
            var investors = (await _investorRepository.QueryDefinitionAsync(e => e.Where(f => oktaIds.Contains(f.OktaId)), cancellationToken)).ToList();

            var orderIds = orders.Select(e => e.OrderId.ToString()).Distinct().ToList();
            var orderData = (await _orderDataRepository.QueryDefinitionAsync(e => e.Where(f => orderIds.Contains(f.Id)), cancellationToken)).ToList();

            Investor GetInvestor(int accountId) =>
                accountDictionary.TryGetValue(accountId, out var oktaId)
                    ? investors.FirstOrDefault(e => e.OktaId == oktaId)
                    : default;

            var results = new GetOrderBookByDbQueryResult { OrderBooks = new List<Domain.Models.OrderBook>() };
            foreach (var order in orders)
            {
                if (order.OrderState == State.FullyExecuted ||
                    (order.OrderState == State.Working && order.StateChangedReason == ChangeReason.Trade))
                {
                    continue;
                }
                var investor = GetInvestor(order.AccountId);
                if (investor is null) continue;
                var id = order.OrderId.ToString();
                var tif = orderData.FirstOrDefault(e => e.Id == id)?.TimeInForce ?? TimeInForce.GTC;

                // special case rejected by system
                if ((order.OrderState is State.Rejected && order.StateChangedReason is ChangeReason.NewInputRejected) ||
                    (order.OrderState is State.Canceled &&
                     order.StateChangedReason is ChangeReason.SystemCanceled_NoMoreMarket or ChangeReason.Expired))
                {
                    var initialOrderBook = await MapOrderBook(order, instruments, investor, tif);
                    initialOrderBook.OrderStatus = "10";
                    results.OrderBooks.Add(initialOrderBook);
                }

                var orderBook = await MapOrderBook(order, instruments, investor, tif);
                results.OrderBooks.Add(orderBook);
            }

            return results;
        }

        private async Task<Domain.Models.OrderBook> MapOrderBook(OrderByState order, IEnumerable<Instrument> instruments, Investor investor, TimeInForce tif)
        {
            var instrument = instruments.FirstOrDefault(e => e.InstrumentId == order.InstrumentId);
            if (instrument is null) return default;
            var asset = await _secMapper.GetAssetIdAsync(instrument.Product1Symbol);
            var currency = await _secMapper.GetAssetIdAsync(instrument.Product2Symbol);
            var orderBook = new Domain.Models.OrderBook
            {
                Id = Guid.NewGuid().ToString("N"),
                LicenseNumber = _secOptions.LicenseNumber,
                DbdNumber = _secOptions.DbdNumber,
                CreateDateTime = order.TimeStamp,
                SecReportDate = order.LastUpdatedDateTime.AddHours(7).ToString("yyyyMMdd"),
                AssetId = asset?.SecAssetId ?? "N/A",
                OrderDateTime = order.OrderState switch
                {
                    State.Working => order.ReceiveDateTime.AddHours(7),
                    _ => order.LastUpdatedDateTime.AddHours(7)
                },
                OrderNo = order.OrderId.ToString(),
                IsRouting = false,
                // This needs to be updated
                // 01 = Normal trade
                // 02 = Market maker
                // 03 = Broker
                // 04 = Dealer
                // 05 = Exchange
                UserRole = "01",
                IsAlgorithmic = false,
                IsShortSell = false,
                IsBuy = order.Side == Side.Buy,
                OrderStatus = order.OrderState switch
                {
                    State.Working => "10",
                    State.Canceled when order.StateChangedReason == ChangeReason.UserModified => "30",
                    State.Canceled => "31",
                    State.Rejected => "31",
                    State.Expired => "31",
                    _ => "N/A"
                },
                OrderTypeCode = order.OrderType switch
                {
                    OrderType.Market => "MKT",
                    OrderType.Limit => "LMT",
                    OrderType.StopMarket => "MKT",
                    OrderType.StopLimit => "STP",
                    OrderType.TrailingStopMarket => "MKT",
                    OrderType.TrailingStopLimit => "STP",
                    _ => "N/A"
                },
                SubTypeCode = order.OrderType switch
                {
                    OrderType.Market => "1",
                    OrderType.Limit when tif == TimeInForce.IOC => "2",
                    OrderType.Limit when tif == TimeInForce.FOK => "3",
                    OrderType.Limit => "1",
                    OrderType.StopMarket => "4",
                    OrderType.StopLimit when tif == TimeInForce.IOC => "2",
                    OrderType.StopLimit when tif == TimeInForce.FOK => "3",
                    OrderType.StopLimit => "1",
                    OrderType.TrailingStopLimit when tif == TimeInForce.IOC => "2",
                    OrderType.TrailingStopLimit when tif == TimeInForce.FOK => "3",
                    OrderType.TrailingStopLimit => "1",
                    OrderType.TrailingStopMarket => "4",
                    _ => "N/A"
                },
                ActiveUntilCode = order.OrderType switch
                {
                    OrderType.Market => "3",
                    OrderType.Limit => "3",
                    OrderType.StopMarket => "3",
                    OrderType.StopLimit => "3",
                    OrderType.TrailingStopMarket => "3",
                    OrderType.TrailingStopLimit => "3",
                    _ => "N/A"
                },
                ActiveFromCode = order.OrderType switch
                {
                    OrderType.Market => "1",
                    OrderType.Limit => "1",
                    OrderType.StopMarket => "1",
                    OrderType.StopLimit => "2",
                    OrderType.TrailingStopMarket => "1",
                    OrderType.TrailingStopLimit => "2",
                    _ => "N/A"
                },
                IsTriggerPrice = order.OrderType is
                    OrderType.StopLimit or
                    OrderType.StopMarket or
                    OrderType.TrailingStopLimit or
                    OrderType.TrailingStopMarket,
                TriggerPrice = order.OrderType switch
                {
                    OrderType.StopLimit => order.StopPrice,
                    OrderType.StopMarket => order.StopPrice,
                    OrderType.TrailingStopLimit => order.StopPrice,
                    OrderType.TrailingStopMarket => order.StopPrice,
                    _ => null
                },
                Quantity = order.DisplayQuantity,
                IsFillOrKill = tif == TimeInForce.FOK,
                CustomerIpAddress = order.IpAddress,
                CurrencyId = currency?.SecAssetId ?? "N/A",
                OrderCurrencyShortName = currency?.SecAssetShortName ?? "N/A",
                OrderPrice = order.OrderType switch
                {
                    OrderType.Market => null,
                    OrderType.StopMarket => null,
                    OrderType.TrailingStopMarket => null,

                    OrderType.Limit => order.Price,
                    OrderType.StopLimit => order.Price,
                    OrderType.TrailingStopLimit => order.Price,

                    _ => null
                },
                OriginalOrderPrice = null,
                CustomerType = _secMapper.GetCustomerType(investor.InvestorType),
                CustomerCode = Uuid.TryParse(investor.Id, out var id) ? id.ToGuid().ToString("N") : "N/A",
                IcebergRemainingQuantity = null,
                IcebergSliceQuantity = null,
                IcebergTotalQuantity = null,
                ActiveUntilDate = null,
                AssetIsin = null,
                CustomerCodeAmlo = null,
                IsRoutingLocal = null,
                RoutingDetail = null
            };

            return orderBook;
        }
    }
}
