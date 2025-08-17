using System;
using System.Linq;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX.Axis.Data;
using F23.StringSimilarity;

namespace Erx.Sec.Reports.Infrastructure.SecMapper
{
    internal class SecMapper : ISecMapper
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IApexService _apexService;
        private readonly ISecMasterData _secMasterData;
        private readonly ISecConfiguration _secConfiguration;

        public SecMapper(
            IExchangeRepository<Investor> investorRepository,
            IApexService apexService,
            ISecMasterData secMasterData,
            ISecConfiguration secConfiguration)
        {
            _investorRepository = investorRepository;
            _apexService = apexService;
            _secMasterData = secMasterData;
            _secConfiguration = secConfiguration;
        }

        public async Task<Investor> GetRemarketerAccountAsync()
        {
            var id = await _secConfiguration.GetRemarketerInvestorIdAsync();
            if (string.IsNullOrWhiteSpace(id)) return default;

            var investor = await _investorRepository.GetEntityByIdAsync(id);
            return investor;
        }

        public async Task<Investor> GetInvestorByAccountIdAsync(int accountId)
        {
            var apexAccount = await _apexService.GetApexAccountNameByIdAsync(accountId);
            if (apexAccount is null) return null;

            var investor = (await _investorRepository.QueryDefinitionAsync(e => e.Where(f => f.OktaId == apexAccount))).FirstOrDefault();
            return investor;
        }

        public async Task<SecDigitalAssetAndCurrency> GetAssetIdAsync(int productId)
        {
            var product = await _apexService.GetProductByIdAsync(productId);
            if (product is null) return null;
            return await GetAssetIdAsync(product.Product);
        }

        public async Task<SecDigitalAssetAndCurrency> GetAssetIdAsync(string symbol)
        {
            var assets = await _secMasterData.GetSecDigitalAssetAndCurrenciesAsync();
            var model = assets.FirstOrDefault(e => string.Equals(e.IntlAssetShortName, symbol, StringComparison.InvariantCultureIgnoreCase));
            return model;
        }

        public async Task<string> GetCountryCodeAsync(string country)
        {
            var countries = await _secMasterData.GetCountriesAsync();
            var secCountry = countries.FirstOrDefault(e => e.CountryFullNameEn.Trim().Equals(country.Trim(), StringComparison.InvariantCultureIgnoreCase));
            if (secCountry is not null) return secCountry.CountryCode;

            secCountry = countries.FirstOrDefault(e => e.CountryShortName.Trim().Equals(country.Trim(), StringComparison.InvariantCultureIgnoreCase));
            return secCountry?.CountryCode;
        }

        public string GetCustomerType(CustomerType? type)
        {
            throw new NotImplementedException();
        }

        public string GetCustomerStatus(CustomerStatus? status)
        {
            throw new NotImplementedException();
        }

        public async Task<string> GetNationalityAsync(string nationality)
        {
            var mappings = await _secMasterData.GetCountryMappingAsync();
            var secCountry = mappings.FirstOrDefault(e =>
                e.ErxCountry.Equals(nationality, StringComparison.InvariantCultureIgnoreCase));
            if (secCountry is null || string.IsNullOrWhiteSpace(secCountry.SecCountry))
            {
                return default;
            }

            var nationalities = await _secMasterData.GetNationalitiesAsync();
            var secNationality = nationalities.FirstOrDefault(e =>
                e.NationalityNameEnglish.Equals(secCountry.SecCountry, StringComparison.InvariantCultureIgnoreCase));

            return secNationality?.Code;
        }

        public string GetEducationLevel(string educationLevel)
        {
            throw new NotImplementedException();
        }

        public string GetOccupation(string occupation)
        {
            throw new NotImplementedException();
        }

        public string GetBusinessType(string businessType)
        {
            throw new NotImplementedException();
        }

        public string GetBusinessAddress(PostalAddress address)
        {
            throw new NotImplementedException();
        }

        public async Task<string> GetLocationAsync(PostalAddress address, string part = null)
        {
            var locations = await _secMasterData.GetLocationsAsync();
            var l = new Levenshtein();
            var lowestScoreLocation = locations
                .Select(e => new
                {
                    Location = e,
                    Score = l.Distance($"{e.SubDistrictNameTh} {e.DistrictNameTh} {e.ProvinceNameTh}",
                        $"แขวง{address.Subregion} เขต{address.City} {address.Region}")
                })
                .OrderBy(e => e.Score)
                .FirstOrDefault();

            var location = locations
                .Select(e => new
                {
                    Location = e,
                    Score = l.Distance($"{e.SubDistrictNameTh} {e.DistrictNameTh} {e.ProvinceNameTh}",
                        $"ตำบล{address.Subregion} อำเภอ{address.City} จังหวัด{address.Region}")
                })
                .OrderBy(e => e.Score)
                .FirstOrDefault();
            if (lowestScoreLocation?.Score > location?.Score) lowestScoreLocation = location;

            location =
                (from loc in locations
                 let subDistrictNameEn = string.IsNullOrWhiteSpace(loc.SubDistrictNameEn) ? string.Empty : loc.SubDistrictNameEn.ToLowerInvariant()
                 let districtNameEn = string.IsNullOrWhiteSpace(loc.DistrictNameEn) ? string.Empty : loc.DistrictNameEn.ToLowerInvariant()
                 let provinceNameEn = string.IsNullOrWhiteSpace(loc.ProvinceNameEn) ? string.Empty : loc.ProvinceNameEn.ToLowerInvariant()
                 let subRegion = string.IsNullOrWhiteSpace(address.Subregion) ? string.Empty : address.Subregion.ToLowerInvariant()
                 let city = string.IsNullOrWhiteSpace(address.City) ? string.Empty : address.City.ToLowerInvariant()
                 let region = string.IsNullOrWhiteSpace(address.Region) ? string.Empty : address.Region.ToLowerInvariant()
                 select new
                 {
                     Location = loc,
                     Score = l.Distance($"{subDistrictNameEn} {districtNameEn} {provinceNameEn}", $"{subRegion} {city} {region}")
                 })
                .OrderBy(e => e.Score)
                .FirstOrDefault();

            if (lowestScoreLocation?.Score > location?.Score) lowestScoreLocation = location;
            return lowestScoreLocation?.Location.LocationCode;
        }

        public async Task<string> GetLocationAsync(string address)
        {
            var locations = await _secMasterData.GetLocationsAsync();
            var l = new Levenshtein();
            address = address.Replace("ต.", "ตำบล")
                .Replace("อ.", "อำเภอ")
                .Replace("จ.", "จังหวัด");
            var location = locations.Select(e => new
            {
                Location = e,
                Score = l.Distance($"{e.SubDistrictNameTh} {e.DistrictNameTh} {e.ProvinceNameTh}", address)
            })
                .OrderBy(e => e.Score)
                .FirstOrDefault();

            return location?.Location.LocationCode;
        }

        public string GetSuitabilityScore(int? score)
        {
            throw new NotImplementedException();
        }

        public string GetNamePrefix(string namePrefix)
        {
            throw new NotImplementedException();
        }

        public string GetThailandIdCardNumber(ThailandIdCardFront idCard)
        {
            throw new NotImplementedException();
        }

        public string GetPassportIdNumber(Passport passport)
        {
            throw new NotImplementedException();
        }

        public async Task<string> GetBankBranchCodeAsync(string branchName)
        {
            var mappings = await _secMasterData.GetBankBranchesAsync();
            var model = mappings.FirstOrDefault(e =>
                            e.BankBranchNameEn.Equals(branchName, StringComparison.InvariantCultureIgnoreCase))
                        ?? mappings.FirstOrDefault(e =>
                            e.BankBranchNameTh.Equals(branchName, StringComparison.InvariantCultureIgnoreCase));
            return model?.BankBranchCode;
        }

        public async Task<string> GetBankShortNameAsync(string bankCode)
        {
            var mappings = await _secMasterData.GetBanksAsync();
            var model = mappings.FirstOrDefault(e =>
                            e.BankCode.Equals(bankCode, StringComparison.InvariantCultureIgnoreCase));
            return model?.BankShortName;
        }

        public string GetWalletFlag(WalletType type)
        {
            throw new NotImplementedException();
        }
    }
}
