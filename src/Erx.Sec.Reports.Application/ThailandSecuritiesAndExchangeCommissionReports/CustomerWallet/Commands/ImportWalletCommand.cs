using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands
{
    public class ImportWalletCommand : IRequest<bool>
    {
    }

    internal class ImportWalletCommandHandler : IRequestHandler<ImportWalletCommand, bool>
    {
        private readonly ILogger _logger;
        private readonly IApexService _apexService;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IWalletService _walletService;
        private readonly IExchangeRepository<Investor> _investorRepository;

        private List<Investor> _investors;
        private List<WalletAddress> _wallets;

        public ImportWalletCommandHandler(
            ILogger logger,
            IApexService apexService,
            IMySqlRepository mySqlRepository,
            IJsonSerializer jsonSerializer,
            IWalletService walletService,
            IExchangeRepository<Investor> investorRepository
        )
        {
            _logger = logger;
            _apexService = apexService;
            _mySqlRepository = mySqlRepository;
            _jsonSerializer = jsonSerializer;
            _walletService = walletService;
            _investorRepository = investorRepository;
        }

        public async Task<bool> Handle(ImportWalletCommand request, CancellationToken cancellationToken)
        {
            try 
            {
                var providers = await _apexService.GetAccountProviderListAsync();
                _logger.Information("Starting ImportWalletCommandHandler with {NumberOfProviders} providers retrieved.", providers.Count());

                if (providers == null) return false;
                var tasks = new List<Task>();            
                var products = await _apexService.GetProductsAsync(true);
                var accountNames = await _mySqlRepository.GetAccountNamesDictionaryAsync();
                _investors = (await _investorRepository.QueryDefinitionAsync(e =>
                    e.Where(i => i.EmailAddresses != null &&
                                 i.EmailAddresses.Any() &&
                                 !i.IsRejectEmailSent &&
                                 i.RejectReason == null &&
                                 i.AccountOpenedDate != null &&
                                 i.AccountClosedDate == null), cancellationToken)).ToList();

                _wallets = await _walletService.GetWalletsAsync();

                _logger.Information("{NumberOfProducts} products, {DictionarySize} accountNames, {NumberOfInvestors} investors, {NumberOfWallets} wallets", products.Count, accountNames?.Count ?? 0, _investors.Count, _wallets.Count);
                foreach (var provider in providers)
                {
                    try
                    {
                        _logger.Information("Processing provider: {ProviderId}", provider.AssetId);

                        var product = products.FirstOrDefault(e => e.ProductId == provider.AssetId);
                        if (product is null)
                        {
                            _logger.Warning("ProductID not found {ProductId}", provider.AssetId);
                            continue;
                        }

                        if (!_jsonSerializer.TryDeserialize(provider.Config, out AccountProviderInfoConfig config) ||
                            config is null ||
                            string.IsNullOrEmpty(config.ColdWalletAddress)) continue;

                        // Create business wallet
                        var coldWallet = _wallets.FirstOrDefault(e => e.ProductId == product.ProductId && e.Address == config.ColdWalletAddress && e.Username is null);
                        if (coldWallet is null)
                        {
                            var wallet = UpdateWalletRequest(new CreateWalletRequest
                            {
                                ProductId = product.ProductId,
                                TokenType = product.Product,
                                WalletAddress = config.ColdWalletAddress,
                                WalletType = WalletType.Cold
                            });

                            await _walletService.CreateWalletAsync(wallet);
                        }

                        // Create investor's cold wallet
                        var x = (
                            from a in accountNames
                            where _investors.FirstOrDefault(e => e.OktaId == a.Value) is not null &&
                                  _wallets.FirstOrDefault(e => e.ProductId == product.ProductId && e.Address == config.ColdWalletAddress && e.Username == a.Value) is null
                            select a).ToList();
                        
                        foreach (var (accountId, username) in x)
                        {
                            _logger.Information("Identified {NumberOfInvestorColdWallets} investor cold wallets to create for this provider.", x.Count);

                            var investor = _investors.FirstOrDefault(e => e.OktaId == username);
                            var investorWallet = _wallets.FirstOrDefault(e => e.ProductId == product.ProductId && e.Address == config.ColdWalletAddress && e.Username == username);
                            if (investor is null ||
                                investorWallet is not null)
                                continue;

                            var wallet = UpdateWalletRequest(new CreateWalletRequest
                            {
                                ProductId = product.ProductId,
                                TokenType = product.Product,
                                WalletAddress = config.ColdWalletAddress,
                                WalletType = WalletType.Cold,
                                AccountId = accountId,
                                IsExternalWallet = false,
                                Username = username
                            });
                            await QueueTasksAsync(tasks, _walletService.CreateWalletAsync(wallet));
                        }

                        // Create investor's additional private wallets
                        await foreach (var depositKeys in _mySqlRepository.GetDepositKeysAsync(1000).WithCancellation(cancellationToken))
                        {
                            if (depositKeys == null)
                            {
                                _logger.Information("Received null depositKeys from repository.");
                                continue;
                            }

                            var keys = (from d in depositKeys
                                        where d.AssetManagerAccountStateInfo.Any(e => e.StateInfo.AssetId == provider.AssetId) &&
                                              accountNames.TryGetValue(d.AccountId, out _)
                                        select d)
                                        .ToList();

                            if (keys == null)
                            {
                                _logger.Information("Keys variable is null after filtering depositKeys.");
                                continue;
                            }

                            _logger.Information("Identified {NumberOfAdditionalWallets} additional wallets to create for this provider.", keys.Count);
                            
                            if (!keys.Any()) continue;

                            await GenerateInvestorWalletTask(keys, accountNames, tasks, provider, product);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(ex, "An error occurred while processing provider.");
                    }
                }

                _logger.Information("Completed processing all providers.");

                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occurred in the Handle method of ImportWalletCommandHandler.");
            }
            return true;
        }

        private CreateWalletRequest UpdateWalletRequest(CreateWalletRequest request)
        {
            try
            {
                var configuration = ConfigurationManager.AppSettings;

                // SiriHubA/B
                if (request.WalletAddress.ToLowerInvariant() == configuration["WalletAddresses:SiriHub"].ToLowerInvariant())
                {
                    request.WalletType = WalletType.Custodian;
                    request.IsExternalWallet = true;
                }
                // XTZ, USDC
                else if (request.WalletAddress.ToLowerInvariant() == configuration["WalletAddresses:XTZ"].ToLowerInvariant() ||
                         request.WalletAddress.ToLowerInvariant() == configuration["WalletAddresses:USDC"].ToLowerInvariant())
                {
                    request.WalletType = WalletType.Hot;
                }
                else
                {
                    _logger.Error("Invalid wallet address: {WalletAddress}", request.WalletAddress);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while updating wallet request");
            }
            return request;
        }

        private async Task QueueTasksAsync(List<Task> tasks, Task task)
        {
            tasks.Add(task);
            if (tasks.Count < 100) return;
            await Task.WhenAll(tasks);
            tasks.Clear();
        }

        private async Task GenerateInvestorWalletTask(
            List<AssetManagerAccountState> keys,
            IReadOnlyDictionary<int, string> accountNames,
            List<Task> tasks,
            AccountProviderInfo provider,
            ApexProduct product)
        {
            foreach (var depositKey in keys)
            {
                if (!accountNames.TryGetValue(depositKey.AccountId, out var username)) continue;

                try
                {
                    var task = CreateInvestorWalletAsync(username, depositKey, provider, product);
                    await QueueTasksAsync(tasks, task);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "An error occurred while processing deposit key: {DepositKey}", depositKey);
                }     
            }
        }

        private async Task CreateInvestorWalletAsync(
            string username,
            AssetManagerAccountState depositKey,
            AccountProviderInfo provider,
            ApexProduct product)
        {
            var accountDepositKeys = depositKey.AssetManagerAccountStateInfo
                .Where(e => e.StateInfo.AssetId == provider.AssetId)
                .SelectMany(e => e.StateInfo.Balances)
                .SelectMany(e => e.BalanceInfo.DepositInfos)
                .ToList();
            if (!accountDepositKeys.Any()) return;

            foreach (var key in from key in accountDepositKeys
                                let investorWallet = _wallets.FirstOrDefault(e => e.ProductId == product.ProductId && e.Address == key && e.Username == username)
                                where investorWallet is null
                                select key)
            {
                await _walletService.CreateWalletAsync(new CreateWalletRequest
                {
                    ProductId = product.ProductId,
                    TokenType = product.Product,
                    WalletAddress = key,
                    WalletType = WalletType.Hot,
                    AccountId = depositKey.AccountId,
                    Username = username
                });
            }
        }
    }
}
