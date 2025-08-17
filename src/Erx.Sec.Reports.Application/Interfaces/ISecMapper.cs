using System.Threading.Tasks;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX.Axis.Data;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ISecMapper
    {
        Task<Investor> GetRemarketerAccountAsync();
        Task<Investor> GetInvestorByAccountIdAsync(int accountId);
        Task<SecDigitalAssetAndCurrency> GetAssetIdAsync(int productId);
        Task<SecDigitalAssetAndCurrency> GetAssetIdAsync(string symbol);
        Task<string> GetCountryCodeAsync(string country);
        string GetCustomerType(CustomerType? type);
        string GetCustomerStatus(CustomerStatus? status);
        Task<string> GetNationalityAsync(string nationality);
        string GetEducationLevel(string educationLevel);
        string GetOccupation(string occupation);
        string GetBusinessType(string businessType);
        string GetBusinessAddress(PostalAddress address);
        Task<string> GetLocationAsync(PostalAddress address, string part = null);
        Task<string> GetLocationAsync(string address);
        string GetSuitabilityScore(int? score);
        string GetNamePrefix(string namePrefix);
        string GetThailandIdCardNumber(ThailandIdCardFront idCard);
        string GetPassportIdNumber(Passport passport);
        Task<string> GetBankBranchCodeAsync(string branchName);
        Task<string> GetBankShortNameAsync(string bankCode);
        string GetWalletFlag(WalletType type);
    }
}
