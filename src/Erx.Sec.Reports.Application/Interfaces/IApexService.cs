using System.Collections.Generic;
using System.Threading.Tasks;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IApexService
    {
        Task<ApexUserInfoResponse> GetUserInfoAsync(string oktaId);
        Task<ApexAccount> GetApexAccountByIdAsync(int accountId);
        Task<string> GetApexAccountNameByIdAsync(int accountId);
        Task<ApexProduct> GetProductByIdAsync(int productId);
        Task<List<ApexProduct>> GetProductsAsync(bool getDisabled = false);
        Task<ApexGetLevel1> GetLevel1Async(int instrumentId);
        Task<DepositInfo> GetDepositInfoAsync(int accountId, int referenceId);
        Task<Domain.DataTransferObjects.AlphaPointMessages.WithdrawTicket> GetWithdrawInfoAsync(int accountId, int referenceId);
        Task<ApexInstrument> GetInstrumentByIdAsync(int instrumentId);
        Task<List<ApexInstrument>> GetInstrumentsAsync();
        bool TryGetIpAddress(long orderIpAddress, out string ipAddress);
        Task<List<ApexAccountInformation>> GetAccountsAsync(int startIndex, int limit);
        Task<List<ApexAccountInformation>> GetAllAccountsAsync(int limit = 100);
        Task<List<ApexAccountPosition>> GetAccountPositionsAsync(int accountId);
        IAsyncEnumerable<List<Position>> GetAllAccountPositionsAsync(int limit = 100);
        Task<List<AccountProviderInfo>> GetAccountProviderListAsync();
    }
}
