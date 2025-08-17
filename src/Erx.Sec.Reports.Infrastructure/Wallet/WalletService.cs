using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.Wallet
{
    internal class WalletService : IWalletService
    {
        private readonly ISecRepository<Domain.Models.Wallet> _secRepository;
        private readonly ILogger _logger;

        public WalletService(ISecRepository<Domain.Models.Wallet> secRepository, ILogger logger)
        {
            _secRepository = secRepository;
            _logger = logger;
        }

        public async Task<WalletAddress> GetBusinessWalletAsync(int productId)
        {
            var walletQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(
                f => f.ProductId == productId && f.Username == null && f.AccountId == null));
            var wallet = walletQuery.OrderByDescending(e => e.CreateDateTime).FirstOrDefault();
            if (wallet is null) return default;
            var walletAddress = new WalletAddress
            {
                ProductId = wallet.ProductId,
                AccountId = wallet.AccountId,
                Username = wallet.Username,
                TokenType = wallet.TokenType,
                CreateDateTime = wallet.CreateDateTime,
                WalletType = wallet.WalletType,
                IsActive = wallet.IsActive,
                IsSmartContract = wallet.IsSmartContract,
                IsExternalWallet = wallet.IsExternalWallet,
                Address = wallet.WalletAddress
            };
            return walletAddress;
        }

        public async Task<List<WalletAddress>> GetBusinessWalletsAsync()
        {
            var walletQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.Username == null && f.AccountId == null));
            var wallets = walletQuery
                .OrderByDescending(e => e.CreateDateTime)
                .Select(e => new WalletAddress
                {
                    ProductId = e.ProductId,
                    AccountId = e.AccountId,
                    Username = e.Username,
                    TokenType = e.TokenType,
                    CreateDateTime = e.CreateDateTime,
                    WalletType = e.WalletType,
                    IsActive = e.IsActive,
                    IsSmartContract = e.IsSmartContract,
                    IsExternalWallet = e.IsExternalWallet,
                    Address = e.WalletAddress
                }).ToList();
            return wallets;
        }

        public async Task<bool> WalletExistsAsync(int productId, string walletAddress, string username = null)
        {
            return (await _secRepository.QueryDefinitionAsync(e => e.Where(
                f => f.ProductId == productId && f.WalletAddress == walletAddress && f.Username == username)))
                .Any();
        }

        public Task CreateWalletAsync(CreateWalletRequest request)
        {
            _logger.Information("Type: {Type} Product: {Product}, Wallet: {Wallet}, Username: {Username}",
                request.WalletType,
                request.TokenType,
                request.WalletAddress,
                string.IsNullOrWhiteSpace(request.Username) ? "ERX" : request.Username);
            var wallet = new Domain.Models.Wallet
            {
                CreateDateTime = DateTime.UtcNow,
                AccountId = request.AccountId,
                Id = Guid.NewGuid().ToString("N"),
                IsActive = true,
                IsSmartContract = request.WalletAddress.StartsWith("KT"),
                Username = request.Username,
                WalletType = request.WalletType,
                ProductId = request.ProductId,
                TokenType = request.TokenType,
                WalletAddress = request.WalletAddress,
                IsExternalWallet = request.IsExternalWallet
            };
            return _secRepository.CreateEntityAsync(wallet);
        }

        public async Task<WalletAddress> GetInvestorWalletAsync(string username, int productId)
        {
            var walletQuery =
                await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.AccountId != null &&
                                                                            f.Username != null &&
                                                                            f.Username == username &&
                                                                            f.ProductId == productId));
            var wallet = walletQuery.OrderByDescending(e => e.CreateDateTime).FirstOrDefault();
            if (wallet is null) return default;
            var walletAddress = new WalletAddress
            {
                ProductId = wallet.ProductId,
                AccountId = wallet.AccountId,
                Username = wallet.Username,
                TokenType = wallet.TokenType,
                CreateDateTime = wallet.CreateDateTime,
                WalletType = wallet.WalletType,
                IsActive = wallet.IsActive,
                IsSmartContract = wallet.IsSmartContract,
                IsExternalWallet = wallet.IsExternalWallet,
                Address = wallet.WalletAddress
            };
            return walletAddress;
        }

        public async Task<List<WalletAddress>> GetWalletsAsync(params string[] wallets)
        {
            try
            {
                var walletQuery = wallets is not null && wallets.Any()
                ? (await _secRepository.QueryAsync(e => wallets.Any(f => f == e.WalletAddress))).ToList()
                : (await _secRepository.QueryAsync()).ToList();
            
                if (walletQuery == null || !walletQuery.Any())
                {
                    // Handle the case where no wallets are found
                    return new List<WalletAddress>();
                }

                var results = walletQuery.OrderByDescending(e => e.CreateDateTime).Select(e => new WalletAddress
                {
                    ProductId = e.ProductId,
                    AccountId = e.AccountId,
                    Username = e.Username,
                    TokenType = e.TokenType,
                    CreateDateTime = e.CreateDateTime,
                    WalletType = e.WalletType,
                    IsActive = e.IsActive,
                    IsSmartContract = e.IsSmartContract,
                    IsExternalWallet = e.IsExternalWallet,
                    Address = e.WalletAddress
                }).ToList();

                return results;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                _logger.Error(ex, "An error occurred while retrieving wallets.");
                throw;
            }
        }

        public async Task<List<WalletAddress>> GetInvestorWalletsAsync(DateTime fromDateTime, DateTime toDateTime)
        {
            var walletQuery = await _secRepository.QueryDefinitionAsync(e =>
                e.Where(f =>
                    f.AccountId != null &&
                    f.Username != null &&
                    f.CreateDateTime >= fromDateTime &&
                    f.CreateDateTime < toDateTime));
            var wallets = walletQuery
                .OrderByDescending(e => e.CreateDateTime)
                .Select(e => new WalletAddress
                {
                    ProductId = e.ProductId,
                    AccountId = e.AccountId,
                    Username = e.Username,
                    TokenType = e.TokenType,
                    CreateDateTime = e.CreateDateTime,
                    WalletType = e.WalletType,
                    IsActive = e.IsActive,
                    IsSmartContract = e.IsSmartContract,
                    IsExternalWallet = e.IsExternalWallet,
                    Address = e.WalletAddress
                }).ToList();
            return wallets;
        }

        public async Task<List<WalletAddress>> GetColdWalletsAsync()
        {
            var walletQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.Username == null && f.WalletType == WalletType.Cold));
            var wallets = walletQuery
                .OrderByDescending(e => e.CreateDateTime)
                .Select(e => new WalletAddress
                {
                    ProductId = e.ProductId,
                    AccountId = e.AccountId,
                    Username = e.Username,
                    TokenType = e.TokenType,
                    CreateDateTime = e.CreateDateTime,
                    WalletType = e.WalletType,
                    IsActive = e.IsActive,
                    IsSmartContract = e.IsSmartContract,
                    IsExternalWallet = e.IsExternalWallet,
                    Address = e.WalletAddress
                }).ToList();
            return wallets;
        }

        public async Task<List<WalletAddress>> GetInvestorWalletsAsync(string username)
        {
            var walletQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.Username == username));
            var wallets = walletQuery
                .OrderByDescending(e => e.CreateDateTime)
                .Select(e => new WalletAddress
                {
                    ProductId = e.ProductId,
                    AccountId = e.AccountId,
                    Username = e.Username,
                    TokenType = e.TokenType,
                    CreateDateTime = e.CreateDateTime,
                    WalletType = e.WalletType,
                    IsActive = e.IsActive,
                    IsSmartContract = e.IsSmartContract,
                    IsExternalWallet = e.IsExternalWallet,
                    Address = e.WalletAddress
                }).ToList();
            return wallets;
        }
    }
}
