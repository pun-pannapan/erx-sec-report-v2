using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ISecConfiguration
    {
        Task<List<string>> GetTypeAsync();
        Task<List<Domain.Models.Configuration>> GetAsync(string type);
        Task CreateAsync(string type, string value, string description);
        Task UpdateAsync(Domain.Models.Configuration config);
        Task DeleteAsync(string id, string type);
        Task<List<Domain.Models.Configuration>> GetExcludedInvestorIdsAsync();
        Task<List<Domain.Models.Configuration>> GetExcludedAccountIdsAsync();
        Task<List<Domain.Models.Configuration>> GetExchangeRateEmailListAsync();
        Task<List<Domain.Models.Configuration>> GetDailyOutstandingEmailListAsync();
        Task<List<Domain.Models.Configuration>> GetDailyTradeConfirmationResultListAsync();
        Task<string> GetRemarketerInvestorIdAsync();
        Task<List<string>> GetWalletIssuersAsync(string productName);
    }
}
