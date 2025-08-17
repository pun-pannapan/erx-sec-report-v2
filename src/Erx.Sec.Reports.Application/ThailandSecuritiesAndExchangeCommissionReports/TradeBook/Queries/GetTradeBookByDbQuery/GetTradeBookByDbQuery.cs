using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GetTradesByDbQuery;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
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

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GetTradeBookByDbQuery
{
    public class GetTradeBookByDbQuery : IRequest<GetTradeBookByDbQueryResult>
    {
        public string DateTime { get; set; }
    }

    internal class GetTradeBookByDbQueryHandler : IRequestHandler<GetTradeBookByDbQuery, GetTradeBookByDbQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IMediator _mediator;
        private readonly ISecMapper _secMapper;
        private readonly IWalletService _walletService;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly SecOptions _secOptions;

        public GetTradeBookByDbQueryHandler(
            IMySqlRepository mySqlRepository,
            IMediator mediator,
            ISecMapper secMapper,
            IWalletService walletService,
            IExchangeRepository<Investor> investorRepository,
            IOptions<SecOptions> secOptions)
        {
            _mySqlRepository = mySqlRepository;
            _mediator = mediator;
            _secMapper = secMapper;
            _walletService = walletService;
            _investorRepository = investorRepository;
            _secOptions = secOptions.Value;
        }

        public async Task<GetTradeBookByDbQueryResult> Handle(GetTradeBookByDbQuery request, CancellationToken cancellationToken)
        {
            var result = new GetTradeBookByDbQueryResult
            {
                TradeBooks = new List<Domain.Models.TradeBook>()
            };
            var instruments = await _mySqlRepository.GetInstrumentsAsync();
            var products = await _mySqlRepository.GetProductsAsync();
            var trades = await _mediator.Send(new GetTradesByDbQuery.GetTradesByDbQuery
            {
                DateTime = request.DateTime
            }, cancellationToken);
            var accountDictionary = await _mySqlRepository.GetAccountNamesDictionaryAsync();
            var oktaIds = trades.Select(e => e.BuyerOrder.AccountId)
                .Union(trades.Select(e => e.SellerOrder.AccountId))
                .Distinct()
                .Where(e => accountDictionary.ContainsKey(e))
                .Select(e => accountDictionary[e])
                .ToList();
            var investors = (await _investorRepository.QueryDefinitionAsync(e => e.Where(f => oktaIds.Contains(f.OktaId)), cancellationToken)).ToList();

            Investor GetInvestor(int accountId) =>
                accountDictionary.TryGetValue(accountId, out var oktaId)
                    ? investors.FirstOrDefault(e => e.OktaId == oktaId)
                    : default;

            foreach (var trade in trades)
            {
                var datetime = trade.TradeTime.AddHours(7);
                var instrument = instruments.FirstOrDefault(e => e.InstrumentId == trade.InstrumentId);
                if (instrument is null) continue;
                var currency = await _secMapper.GetAssetIdAsync(instrument.Product2Symbol);
                var product1 = products.FirstOrDefault(e => e.Id == instrument.Product1Id);
                var product2 = products.FirstOrDefault(e => e.Id == instrument.Product2Id);
                var product1Wallet = await _walletService.GetBusinessWalletAsync(product1.Id);
                var product2Wallet = await _walletService.GetBusinessWalletAsync(product2.Id);
                var asset = await _secMapper.GetAssetIdAsync(instrument.Product1Symbol);

                var data = new Domain.Models.TradeBook
                {
                    Instrument = instrument,
                    BuyerAccountId = trade.BuyerOrder.AccountId,
                    SellerAccountId = trade.SellerOrder.AccountId
                };
                data.Id = Guid.NewGuid().ToString("N");
                data.LicenseNumber = _secOptions.LicenseNumber;
                data.DbdNumber = _secOptions.DbdNumber;
                data.CreateDateTime = datetime;
                data.SecReportDate = datetime.ToString("yyyyMMdd");
                data.TradeDateTime = datetime;
                data.TradeNo = trade.TradeId.ToString();
                data.ExecutionQuantity = trade.Quantity;
                data.ExecutionPrice = trade.Price;
                data.ExecutionValueThaiBaht = decimal.Round(trade.Value, 2, MidpointRounding.ToZero);
                data.ExecutionValue = trade.Value;
                data.CurrencyId = currency?.SecAssetId ?? "N/A";
                data.AssetId = asset?.SecAssetId ?? "N/A";
                data.TradeType = "10";

                // Buyer
                var buyer = GetInvestor(trade.BuyerOrder.AccountId);
                data.BuyOrderNo = trade.BuyerOrder.OrderId.ToString();
                data.BuyIsRouting = null;
                data.BuyIsAlgorithmic = false;
                data.BuyCustomerCodeAmlo = null;
                data.BuyOrderDateTime = trade.BuyerOrder.OrderDateTime.AddHours(7);
                data.BuyCustomerType = _secMapper.GetCustomerType(buyer.InvestorType);
                data.BuyCustomerCode = Uuid.TryParse(buyer.Id, out var buyerId) ? buyerId.ToGuid().ToString("N") : "N/A";
                data.BuyUserRole = "01";
                data.BuyAssetBusinessWalletAddress = product1Wallet?.Address ?? "N/A";
                data.BuyCurrencyBusinessWalletAddress = product2.ProductType == ProductType.NationalCurrency ? null : product2Wallet?.Address ?? "N/A";
                data.BuyAssetCustomerWalletAddress = product1Wallet?.Address ?? "N/A";
                data.BuyCurrencyCustomerWalletAddress = product2.ProductType == ProductType.NationalCurrency ? null : product2Wallet?.Address ?? "N/A";

                var (buyFee, buyRoundupFee, buyAssetId) = await GetFeeAsync(products, trade, Side.Buy);
                data.BuyExecutionFee = buyFee;
                data.BuyExecutionFeeThaiBaht = buyRoundupFee;
                data.BuyExecutionFeeCurrency = buyAssetId;

                // Seller
                var seller = GetInvestor(trade.SellerOrder.AccountId);
                data.SellOrderNo = trade.SellerOrder.OrderId.ToString();
                data.SellIsRouting = null;
                data.SellIsAlgorithmic = false;
                data.SellCustomerCodeAmlo = null;
                data.SellOrderDateTime = trade.SellerOrder.OrderDateTime.AddHours(7);
                data.SellCustomerType = _secMapper.GetCustomerType(seller.InvestorType);
                data.SellCustomerCode = Uuid.TryParse(seller.Id, out var sellerId) ? sellerId.ToGuid().ToString("N") : "N/A";
                data.SellUserRole = "01";
                data.SellAssetBusinessWalletAddress = product1Wallet?.Address ?? "N/A";
                data.SellCurrencyBusinessWalletAddress = product2.ProductType == ProductType.NationalCurrency ? null : product2Wallet?.Address ?? "N/A";
                data.SellAssetCustomerWalletAddress = product1Wallet?.Address ?? "N/A";
                data.SellCurrencyCustomerWalletAddress = product2.ProductType == ProductType.NationalCurrency ? null : product2Wallet?.Address ?? "N/A";

                var (sellFee, sellRoundupFee, sellAssetId) = await GetFeeAsync(products, trade, Side.Sell);
                data.SellExecutionFee = sellFee;
                data.SellExecutionFeeThaiBaht = sellRoundupFee;
                data.SellExecutionFeeCurrency = sellAssetId;

                data.SellIsShortSell = false;

                result.TradeBooks.Add(data);
            }

            return result;
        }

        private async Task<(decimal, decimal, string)> GetFeeAsync(List<Product> products, GetTradesByDbQueryResult trade, Side side)
        {
            var order = side == Side.Buy ? trade.BuyerOrder : trade.SellerOrder;
            var feeProduct = products.FirstOrDefault(e => e.Id == order.FeeProductId);
            var secAssetId = (await _secMapper.GetAssetIdAsync(order.FeeProductId))?.SecAssetId ?? "N/A";
            if (feeProduct.Symbol == "THB")
            {
                return (order.Fee, decimal.Round(order.Fee, 2, MidpointRounding.ToZero), secAssetId);
            }

            var fee = await _mySqlRepository.GetFeeByInstrumentAsync(trade.InstrumentId, order.AccountId);
            var loyaltyDiscount = await _mySqlRepository.GetLoyaltyFeeAsync();
            var feeThaiBaht = trade.Value * fee.FeePercentage;
            var discountThaiBaht = feeThaiBaht * loyaltyDiscount.DiscountPercentage;
            var totalFee = feeThaiBaht - discountThaiBaht;
            return (order.Fee, decimal.Round(totalFee, 2, MidpointRounding.ToZero), secAssetId);
        }
    }
}
