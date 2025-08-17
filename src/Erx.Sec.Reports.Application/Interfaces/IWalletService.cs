using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IWalletService
    {
        Task<WalletAddress> GetBusinessWalletAsync(int productId);
        Task<List<WalletAddress>> GetBusinessWalletsAsync();
        Task<bool> WalletExistsAsync(int productId, string walletAddress, string username = null);
        Task CreateWalletAsync(CreateWalletRequest request);
        Task<WalletAddress> GetInvestorWalletAsync(string username, int productId);
        Task<List<WalletAddress>> GetInvestorWalletsAsync(DateTime fromDateTime, DateTime toDateTime);
        Task<List<WalletAddress>> GetInvestorWalletsAsync(string username);
        Task<List<WalletAddress>> GetWalletsAsync(params string[] wallets);
        Task<List<WalletAddress>> GetColdWalletsAsync();
    }
}
