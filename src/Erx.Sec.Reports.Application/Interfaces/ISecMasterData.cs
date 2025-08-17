using System.Collections.Generic;
using System.Threading.Tasks;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ISecMasterData
    {
        Task<List<SecDigitalAssetAndCurrency>> GetSecDigitalAssetAndCurrenciesAsync();
        Task<List<Country>> GetCountriesAsync();
        Task<List<CountryMapping>> GetCountryMappingAsync();
        Task<List<SecNationality>> GetNationalitiesAsync();
        Task<List<Location>> GetLocationsAsync();
        Task<List<MasterBank>> GetBanksAsync();
        Task<List<MasterBankBranch>> GetBankBranchesAsync();
    }
}
