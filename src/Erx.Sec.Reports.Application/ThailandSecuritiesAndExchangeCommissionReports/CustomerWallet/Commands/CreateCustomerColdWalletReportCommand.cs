using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GetTradeBookByDbQuery;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands
{
    public class CreateCustomerColdWalletReportCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class CreateCustomerColdWalletReportCommandHandler : IRequestHandler<CreateCustomerColdWalletReportCommand, bool>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecRepository<DtwReport> _dtwRepository;
        private readonly IWalletService _walletService;
        private readonly ISecMapper _secMapper;
        private readonly IOptions<SecOptions> _secOptions;
        private readonly ISecRepository<Domain.Models.CustomerWallet> _secRepository;
        private readonly HashSet<string> _reportedWallets = new();
        private readonly IMediator _mediator;
        private readonly ISecConfiguration _configuration;

        public CreateCustomerColdWalletReportCommandHandler(
            IDateTimeProvider dateTimeProvider,
            ISecRepository<DtwReport> dtwRepository,
            IWalletService walletService,
            ISecMapper secMapper,
            IOptions<SecOptions> secOptions,
            ISecRepository<Domain.Models.CustomerWallet> secRepository,
            IMediator mediator,
            ISecConfiguration configuration
        )
        {
            _dateTimeProvider = dateTimeProvider;
            _dtwRepository = dtwRepository;
            _walletService = walletService;
            _secMapper = secMapper;
            _secOptions = secOptions;
            _secRepository = secRepository;
            _mediator = mediator;
            _configuration = configuration;
        }

        public async Task<bool> Handle(CreateCustomerColdWalletReportCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var fromDateTime = new DateTime(datetime.Year, datetime.Month, 1);
            var toDateTime = fromDateTime.AddMonths(1);

            var wallets = new Dictionary<string, Domain.Models.CustomerWallet>();
            await GetDtwTransactionsAsync(wallets, fromDateTime, toDateTime, cancellationToken);
            await GetTradesAsync(wallets, fromDateTime, toDateTime, cancellationToken);
            foreach (var (key, wallet) in wallets)
            {
                await CreateBusinessWalletAsync(wallet, cancellationToken);
            }

            return true;
        }

        private async Task GetDtwTransactionsAsync(Dictionary<string, Domain.Models.CustomerWallet> wallets, DateTime fromDateTime, DateTime toDateTime, CancellationToken token)
        {
            var query = _dtwRepository.QueryDefinitionAsyncEnumerable(e => e.Where(
                    f => f.ReportDateTime >= fromDateTime && f.ReportDateTime < toDateTime && f.CustomerWalletAddress != null),
                token);
            await foreach (var chunk in query.WithCancellation(token))
            {
                foreach (var r in chunk.Where(r => r.ReportDateTime.HasValue))
                {
                    if (r.AccountTransactionMessage is null) continue;

                    await CreateWalletAsync(
                        wallets,
                        r.CustomerCode,
                        r.AccountTransactionMessage.ProductId,
                        r.AccountTransactionMessage.AccountId,
                        r.ReportDateTime.Value);
                }
            }
        }

        private async Task GetTradesAsync(Dictionary<string, Domain.Models.CustomerWallet> wallets, DateTime fromDateTime, DateTime toDateTime, CancellationToken token)
        {
            while (fromDateTime <= toDateTime)
            {
                var tradeBooks = await _mediator.Send(new GetTradeBookByDbQuery
                {
                    DateTime = fromDateTime.ToString("yyyy-MM-dd")
                }, token);

                foreach (var tradeBook in tradeBooks.TradeBooks)
                {
                    await CreateWalletAsync(wallets,
                        tradeBook.BuyCustomerCode,
                        tradeBook.Instrument.Product1Id,
                        tradeBook.BuyerAccountId,
                        tradeBook.TradeDateTime!.Value);

                    await CreateWalletAsync(wallets,
                        tradeBook.SellCustomerCode,
                        tradeBook.Instrument.Product1Id,
                        tradeBook.SellerAccountId,
                        tradeBook.TradeDateTime!.Value);

                    await CreateWalletAsync(wallets,
                        tradeBook.BuyCustomerCode,
                        tradeBook.Instrument.Product2Id,
                        tradeBook.BuyerAccountId,
                        tradeBook.TradeDateTime!.Value);

                    await CreateWalletAsync(wallets,
                        tradeBook.SellCustomerCode,
                        tradeBook.Instrument.Product2Id,
                        tradeBook.SellerAccountId,
                        tradeBook.TradeDateTime!.Value);
                }
                fromDateTime = fromDateTime.AddDays(1);
            }
        }

        private async Task CreateWalletAsync(
            Dictionary<string, Domain.Models.CustomerWallet> wallets,
            string customerCode,
            int productId,
            int accountId,
            DateTime reportDateTime)
        {
            var key = $"{customerCode}|{productId}";
            if (wallets.TryGetValue(key, out var wallet))
            {
                if (wallet.ReportDate > reportDateTime)
                {
                    wallet.ReportDate = reportDateTime;
                    wallet.SecReportDate = reportDateTime.ToString("yyyyMMdd");
                    wallet.RegisteredDate = reportDateTime;
                }

                return;
            }
            var businessWallet = await _walletService.GetBusinessWalletAsync(productId);
            var investor = await _secMapper.GetInvestorByAccountIdAsync(accountId);
            if (businessWallet is null || investor is null)
            {
                return;
            }

            wallet = await MapAsync(investor, businessWallet, reportDateTime);
            if (wallet is null) return;
            wallets.Add(key, wallet);
        }

        private async Task<Domain.Models.CustomerWallet> MapAsync(Investor investor, WalletAddress wallet, DateTime reportDateTime)
        {
            if (wallet is null || string.IsNullOrWhiteSpace(wallet.Address)) return default;
            var customerCode = Uuid.TryParse(investor.Id, out var id) ? id.ToGuid().ToString("N") : null;
            var key = $"{customerCode}|{wallet.ProductId}|{wallet.Address}";

            if (_reportedWallets.Contains(key)) return default;
            var query = await _secRepository.QueryDefinitionAsync(e => e.Where(
                f => f.CustomerCode == customerCode &&
                     f.Address.ProductId == wallet.ProductId &&
                     f.Address.Address == wallet.Address));
            var result = query.FirstOrDefault();
            if (result is not null)
            {
                _reportedWallets.Add($"{customerCode}|{wallet.ProductId}|{wallet.Address}");
                return default;
            }

            var asset = await _secMapper.GetAssetIdAsync(wallet.TokenType);
            var centralWallet = await _walletService.GetBusinessWalletAsync(wallet.ProductId);
            var customerWallet = new Domain.Models.CustomerWallet();

            customerWallet.Id = Uuid.NewUuid().ToString();
            customerWallet.LicenseNumber = _secOptions.Value.LicenseNumber;
            customerWallet.DbdNumber = _secOptions.Value.DbdNumber;
            customerWallet.SecReportDate = reportDateTime.ToString("yyyyMMdd");
            customerWallet.ReportDate = reportDateTime;
            customerWallet.RegisteredDate = reportDateTime;
            customerWallet.IsUpdate = false;
            customerWallet.CustomerCode = string.IsNullOrWhiteSpace(customerCode) ? "N/A" : customerCode;
            customerWallet.CustomerCodeAmlo = null;
            customerWallet.WalletType = wallet.IsExternalWallet ? "30" : "10";
            customerWallet.IsDepositWallet = true;
            customerWallet.WalletFlag = _secMapper.GetWalletFlag(wallet.WalletType);
            customerWallet.IsGenByBusiness = true;
            customerWallet.WalletIssuer = await _configuration.GetWalletIssuersAsync(wallet.TokenType) ?? _secOptions.Value.Issuers;
            customerWallet.WalletAddress = wallet.Address ?? "N/A";
            customerWallet.AssetId = asset?.SecAssetId ?? "N/A";
            customerWallet.AssetShortName = asset?.SecAssetShortName ?? "N/A";
            customerWallet.AssetIsin = null;

            customerWallet.BusinessWalletFlag = centralWallet is null ? "N/A" : _secMapper.GetWalletFlag(centralWallet.WalletType);
            customerWallet.BusinessWalletFlagDetail = null;
            customerWallet.BusinessWalletAddress = centralWallet is null ? "N/A" : centralWallet.Address;

            customerWallet.Investor = investor;
            customerWallet.Address = wallet;
            customerWallet.CreateDateTime = DateTimeOffset.UtcNow;

            return customerWallet;
        }

        private async Task CreateBusinessWalletAsync(
            Domain.Models.CustomerWallet wallet,
            CancellationToken cancellationToken)
        {
            var investorWalletQuery = await _secRepository.QueryDefinitionAsync(e =>
                    e.Where(f => f.CustomerCode == wallet.CustomerCode &&
                                 f.Address.ProductId == wallet.Address.ProductId &&
                                 f.WalletAddress == wallet.WalletAddress &&
                                 f.BusinessWalletAddress == wallet.BusinessWalletAddress),
                cancellationToken);
            var investorWallet = investorWalletQuery.FirstOrDefault();
            if (investorWallet is null)
            {
                await _secRepository.CreateEntityAsync(wallet);
            }
            else
            {
                wallet.Id = investorWallet.Id;
                await _secRepository.UpdateEntityAsync(wallet);
            }
        }
    }
}
