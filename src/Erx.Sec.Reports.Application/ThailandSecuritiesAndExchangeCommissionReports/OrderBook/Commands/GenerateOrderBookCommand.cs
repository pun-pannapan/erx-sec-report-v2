using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class GenerateOrderBookCommand : IRequest<Domain.Models.OrderBook>
    {
        public OrderState OrderState { get; set; }
        public Investor Investor { get; set; }
    }

    internal class GenerateOrderBookCommandHandler : IRequestHandler<GenerateOrderBookCommand, Domain.Models.OrderBook>
    {
        private readonly IApexService _apexService;
        private readonly ISecMapper _secMapper;
        private readonly SecOptions _secOptions;

        public GenerateOrderBookCommandHandler(IApexService apexService, ISecMapper secMapper, IOptions<SecOptions> secOptions)
        {
            _apexService = apexService;
            _secMapper = secMapper;
            _secOptions = secOptions.Value;
        }

        public async Task<Domain.Models.OrderBook> Handle(GenerateOrderBookCommand request, CancellationToken cancellationToken)
        {
            var message = request.OrderState;
            var investor = request.Investor;
            var datetime = new DateTime(message.ReceiveTimeUtcTicks).AddHours(7);
            var instrument = await _apexService.GetInstrumentByIdAsync(message.InstrumentId);
            var asset = await _secMapper.GetAssetIdAsync(instrument.Product1Symbol);
            var currency = await _secMapper.GetAssetIdAsync(instrument.Product2Symbol);

            var orderBook = new Domain.Models.OrderBook
            {
                Id = Guid.NewGuid().ToString("N"),
                LicenseNumber = _secOptions.LicenseNumber,
                DbdNumber = _secOptions.DbdNumber,
                CreateDateTime = datetime,
                SecReportDate = datetime.ToString("yyyyMMdd"),
                AssetId = asset?.SecAssetId ?? "N/A",
                OrderDateTime = datetime,
                OrderNo = message.OrderId.ToString(),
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
                IsBuy = message.Side == Side.Buy,
                OrderStatus = message.State switch
                {
                    State.Working => "10",
                    State.Canceled when message.StateChangedReason == ChangeReason.UserModified => "30",
                    State.Canceled => "31",
                    State.Rejected => "31",
                    State.Expired => "31",
                    _ => "N/A"
                },
                OrderTypeCode = message.OrderType switch
                {
                    OrderType.Market => "MKT",
                    OrderType.Limit => "LMT",
                    OrderType.StopMarket => "MKT",
                    OrderType.StopLimit => "STP",
                    OrderType.TrailingStopMarket => "MKT",
                    OrderType.TrailingStopLimit => "STP",
                    _ => "N/A"
                },
                SubTypeCode = message.OrderType switch
                {
                    OrderType.Market => "1",
                    OrderType.Limit when message.TIF == TimeInForce.IOC => "2",
                    OrderType.Limit when message.TIF == TimeInForce.FOK => "3",
                    OrderType.Limit => "1",
                    OrderType.StopMarket => "4",
                    OrderType.StopLimit => "2",
                    OrderType.TrailingStopMarket => "4",
                    OrderType.TrailingStopLimit => "2",
                    _ => "N/A"
                },
                ActiveUntilCode = message.OrderType switch
                {
                    OrderType.Market => "3",
                    OrderType.Limit => "3",
                    OrderType.StopMarket => "3",
                    OrderType.StopLimit => "3",
                    OrderType.TrailingStopMarket => "3",
                    OrderType.TrailingStopLimit => "3",
                    _ => "N/A"
                },
                ActiveFromCode = message.OrderType switch
                {
                    OrderType.Market => "1",
                    OrderType.Limit => "1",
                    OrderType.StopMarket => "1",
                    OrderType.StopLimit => "2",
                    OrderType.TrailingStopMarket => "1",
                    OrderType.TrailingStopLimit => "2",
                    _ => "N/A"
                },
                IsTriggerPrice = message.OrderType switch
                {
                    OrderType.StopMarket => true,
                    OrderType.StopLimit => true,
                    OrderType.TrailingStopMarket => true,
                    OrderType.TrailingStopLimit => true,
                    _ => false
                },
                TriggerPrice = message.OrderType switch
                {
                    OrderType.StopMarket => (await _apexService.GetLevel1Async(message.InstrumentId))?.LastTradedPx,
                    OrderType.StopLimit => message.StopPrice == 0 ? 0.00000001m : 0,
                    OrderType.TrailingStopMarket => (await _apexService.GetLevel1Async(message.InstrumentId))?.LastTradedPx,
                    OrderType.TrailingStopLimit => message.StopPrice == 0 ? 0.00000001m : 0,
                    _ => null
                },
                Quantity = message.DisplayQuantity,
                IsFillOrKill = message.TIF == TimeInForce.FOK,
                CustomerIpAddress = string.IsNullOrWhiteSpace(message.IPAddress) ? "N/A" : message.IPAddress,
                CurrencyId = currency?.SecAssetId ?? "N/A",
                OrderCurrencyShortName = currency?.SecAssetShortName ?? "N/A",
                OrderPrice = message.OrderType switch
                {
                    OrderType.Limit => message.LimitPrice,
                    OrderType.StopLimit => message.LimitPrice,
                    OrderType.TrailingStopLimit => message.LimitPrice,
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
                RoutingDetail = null,
                OrderState = message,
                OmsInstrument = instrument
            };

            return orderBook;
        }
    }
}
