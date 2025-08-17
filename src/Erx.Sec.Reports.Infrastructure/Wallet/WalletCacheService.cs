using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Serilog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.Wallet
{
    internal class WalletCacheService : IWalletService
    {
        private readonly IWalletService _walletService;
        private readonly ICache _cache;
        private readonly ILogger _logger;

        public WalletCacheService(IWalletService walletService, ICache cache, ILogger logger)
        {
            _walletService = walletService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<WalletAddress> GetBusinessWalletAsync(int productId)
        {
            var key = $"{nameof(WalletCacheService)}.{nameof(GetBusinessWalletAsync)}.{productId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<WalletAddress>(key);
                return cached;
            }

            var wallet = await _walletService.GetBusinessWalletAsync(productId);
            if (wallet is null)
            {
                _logger.Warning("Business wallet not found: {ProductId}", productId);
            }
            var timespan = wallet is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, wallet, timespan);
            return wallet;
        }

        public Task<List<WalletAddress>> GetBusinessWalletsAsync() => _walletService.GetBusinessWalletsAsync();

        public Task<bool> WalletExistsAsync(int productId, string walletAddress, string username = null) =>
            _walletService.WalletExistsAsync(productId, walletAddress, username);

        public async Task CreateWalletAsync(CreateWalletRequest request)
        {
            await _walletService.CreateWalletAsync(request);
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                var key = $"{nameof(WalletCacheService)}.{nameof(GetColdWalletsAsync)}";
                await _cache.RemoveAsync(key);
                await GetColdWalletsAsync();
            }
            else
            {
                var key = $"{nameof(WalletCacheService)}.{nameof(GetInvestorWalletsAsync)}.{request.Username}";
                await _cache.RemoveAsync(key);
                await GetInvestorWalletsAsync(request.Username);
            }
        }

        public async Task<WalletAddress> GetInvestorWalletAsync(string username, int productId)
        {
            var key = $"{nameof(WalletCacheService)}.{nameof(GetInvestorWalletAsync)}.{username}.{productId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<WalletAddress>(key);
                return cached;
            }

            var wallet = await _walletService.GetInvestorWalletAsync(username, productId);
            if (wallet is null)
            {
                _logger.Warning("Investor wallet not found: Okta ID: {OktaId}, Product ID: {ProductId}", username, productId);
            }
            var timespan = wallet is null ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            await _cache.SetRecordAsync(key, wallet, timespan);
            return wallet;
        }

        public Task<List<WalletAddress>> GetInvestorWalletsAsync(DateTime fromDateTime, DateTime toDateTime) =>
            _walletService.GetInvestorWalletsAsync(fromDateTime, toDateTime);

        public async Task<List<WalletAddress>> GetInvestorWalletsAsync(string username)
        {
            var key = $"{nameof(WalletCacheService)}.{nameof(GetInvestorWalletsAsync)}.{username}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<WalletAddress>>(key);
                return cached;
            }

            var wallet = await _walletService.GetInvestorWalletsAsync(username);
            if (wallet is null)
            {
                _logger.Warning("Investor wallet not found: Okta ID: {OktaId}", username);
            }
            var timespan = wallet is null ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            await _cache.SetRecordAsync(key, wallet, timespan);
            return wallet;
        }

        public Task<List<WalletAddress>> GetWalletsAsync(params string[] wallets) =>
            _walletService.GetWalletsAsync(wallets);

        public async Task<List<WalletAddress>> GetColdWalletsAsync()
        {
            var key = $"{nameof(WalletCacheService)}.{nameof(GetColdWalletsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<WalletAddress>>(key);
                return cached;
            }

            var wallet = await _walletService.GetColdWalletsAsync();
            if (wallet is null)
            {
                _logger.Warning("Cold wallet not found");
            }
            var timespan = wallet is null ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            await _cache.SetRecordAsync(key, wallet, timespan);
            return wallet;
        }
    }
}
