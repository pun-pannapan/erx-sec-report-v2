using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX.Axis.Data;
using Serilog;
using System;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.SecMapper
{
    internal class SecCacheMapper : ISecMapper
    {
        private readonly ICache _cache;
        private readonly ISecMapper _secMapper;
        private readonly ILogger _logger;

        public SecCacheMapper(ICache cache, ISecMapper secMapper, ILogger logger)
        {
            _cache = cache;
            _secMapper = secMapper;
            _logger = logger;
        }

        public async Task<Investor> GetRemarketerAccountAsync()
        {
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetRemarketerAccountAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<Investor>(key);
                return cached;
            }

            var investor = await _secMapper.GetRemarketerAccountAsync();
            if (investor is null)
            {
                _logger.Warning("Remarketer id not found");
            }
            var timespan = investor is null ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            await _cache.SetRecordAsync(key, investor, timespan);
            return investor;
        }

        public async Task<Investor> GetInvestorByAccountIdAsync(int accountId)
        {
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetInvestorByAccountIdAsync)}.{accountId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<Investor>(key);
                return cached;
            }

            var investor = await _secMapper.GetInvestorByAccountIdAsync(accountId);
            if (investor is null)
            {
                _logger.Warning("Investor id not found: {AccountId}", accountId);
            }
            var timespan = investor is null ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            await _cache.SetRecordAsync(key, investor, timespan);
            return investor;
        }

        public async Task<SecDigitalAssetAndCurrency> GetAssetIdAsync(int productId)
        {
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetAssetIdAsync)}.{productId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<SecDigitalAssetAndCurrency>(key);
                return cached;
            }

            var product = await _secMapper.GetAssetIdAsync(productId);
            if (product is null)
            {
                _logger.Warning("Product id not found: {ProductId}", productId);
            }
            var timespan = product is null ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            await _cache.SetRecordAsync(key, product, timespan);
            return product;
        }

        public async Task<SecDigitalAssetAndCurrency> GetAssetIdAsync(string symbol)
        {
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetAssetIdAsync)}.{symbol}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<SecDigitalAssetAndCurrency>(key);
                return cached;
            }

            var product = await _secMapper.GetAssetIdAsync(symbol);
            if (product is null)
            {
                _logger.Warning("Product symbol not found: {Symbol}", symbol);
            }
            var timespan = product is null ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            await _cache.SetRecordAsync(key, product, timespan);
            return product;
        }

        public async Task<string> GetCountryCodeAsync(string country)
        {
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetCountryCodeAsync)}.{country}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<string>(key);
                return cached;
            }

            var code = string.IsNullOrWhiteSpace(country) ? null : await _secMapper.GetCountryCodeAsync(country);
            var timespan = string.IsNullOrWhiteSpace(code) ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            if (string.IsNullOrWhiteSpace(code))
            {
                _logger.Warning("Country not found: {Country}", country);
                code = "0102199999";
            }
            await _cache.SetRecordAsync(key, code, timespan);
            return code;
        }

        public string GetCustomerType(CustomerType? type)
        {
            return type.HasValue ? ((int)type.Value).ToString() : "-";
        }

        public string GetCustomerStatus(CustomerStatus? status)
        {
            return status switch
            {
                CustomerStatus.AccreditedInvestor => "AI",
                CustomerStatus.HighNetWorth => "HNW",
                CustomerStatus.InstitutionInvestor => "II",
                CustomerStatus.OtherInvestor => "OT",
                CustomerStatus.RetailInvestor => "RI",
                CustomerStatus.UltraHighNetWorth => "UHNW",
                _ => "RI"
            };
        }

        public async Task<string> GetNationalityAsync(string nationality)
        {
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetNationalityAsync)}.{nationality}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<string>(key);
                return cached;
            }

            var code = string.IsNullOrWhiteSpace(nationality) ? null : await _secMapper.GetNationalityAsync(nationality);
            var timespan = string.IsNullOrWhiteSpace(code) ? TimeSpan.FromMinutes(10) : TimeSpan.FromMinutes(60);
            if (string.IsNullOrWhiteSpace(code))
            {
                _logger.Warning("Nationality not found: {Nationality}", nationality);
                code = "0102199999";
            }
            await _cache.SetRecordAsync(key, code, timespan);
            return code;
        }

        public string GetEducationLevel(string educationLevel)
        {
            return educationLevel switch
            {
                "Below Bachelor's degree" => "10",
                "Bachelor's degree" => "20",
                "Master's degree" => "30",
                "Doctoral degree" => "40",
                _ => "99"
            };
        }

        public string GetOccupation(string occupation)
        {
            return occupation switch
            {
                "Business Owner / Commerce" => "103",
                "Private Sector Employee" => "102",
                "Government Official" => "101",
                "State Enterprise Employee" => "101",
                "Housewife / Househusband" => "105",
                "Politician" => "108",
                "Freelancer" => "104",
                "Student" => "106",
                "Retired / Pensioner" => "107",
                _ => "999"
            };
        }

        public string GetBusinessType(string businessType)
        {
            return businessType switch
            {
                "Jewelry / Gold Trading" => "106",
                "Antique Trading" => "106",
                "Foreign Currency Exchange" => "107",
                "Domestic or International Money Transfer" => "107",
                "Casino / Gambling" => "108",
                "Entertainment Business" => "111",
                "Armament" => "110",
                "Recruitment Agency" => "112",
                "Travel Industry/ Travel Agency" => "109",
                "Insurance / Assurance" => "103",
                "Financial Service / Banking" => "104",
                "Property / Real Estate" => "105",
                "Hotel / Restaurant" => "111",
                "Police / Military Officials" => "101",
                "Judge / Prosecutor" => "101",
                "Civil Service" => "101",
                _ => "999"
            };
        }

        public string GetBusinessAddress(PostalAddress address)
        {
            if (address is null) return default;

            return $"{address.Housename} {address.Street} {address.Neighborhood}".Trim();
        }

        public async Task<string> GetLocationAsync(PostalAddress address, string part = null)
        {
            if (address?.Country is null) return default;
            if (!address.Country.CountryName.Equals("thailand", StringComparison.InvariantCultureIgnoreCase))
                return string.IsNullOrWhiteSpace(part) ? default : part;

            var key = $"{nameof(SecCacheMapper)}.{nameof(GetLocationAsync)}.{address.Subregion}.{address.City}.{address.Region}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<string>(key);
                return cached;
            }

            var code = await _secMapper.GetLocationAsync(address, part);
            var timespan = string.IsNullOrWhiteSpace(code) ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(5);
            await _cache.SetRecordAsync(key, code, timespan);
            return code;
        }

        public async Task<string> GetLocationAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return default;
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetLocationAsync)}.{address}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<string>(key);
                return cached;
            }

            var code = await _secMapper.GetLocationAsync(address);
            var timespan = string.IsNullOrWhiteSpace(code) ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(5);
            await _cache.SetRecordAsync(key, code, timespan);
            return code;
        }

        public string GetSuitabilityScore(int? score)
        {
            if (score is null) return default;
            var code = score switch
            {
                < 15 => "10",
                <= 21 => "20",
                <= 29 => "30",
                <= 36 => "40",
                _ => "50"
            };

            return code;
        }

        public string GetNamePrefix(string namePrefix)
        {
            if (string.IsNullOrWhiteSpace(namePrefix)) return "0101699999";
            return namePrefix.Trim().Replace(".", string.Empty).ToLowerInvariant() switch
            {
                "mr" => "0101600113",
                "นาย" => "0101600113",

                "miss" => "0101600110",
                "นางสาว" => "0101600110",

                "mrs" => "0101600109",
                "นาง" => "0101600109",

                "บริษัทจำกัด" => "0101600001",
                _ => "0101699999"
            };
        }

        public string GetThailandIdCardNumber(ThailandIdCardFront idCard)
        {
            if (idCard is null || string.IsNullOrWhiteSpace(idCard.IdNumber)) return default;
            return idCard.IdNumber.Replace(" ", string.Empty).Trim();
        }

        public string GetPassportIdNumber(Passport passport)
        {
            if (passport is null || string.IsNullOrWhiteSpace(passport.PassportNumber)) return default;
            return passport.PassportNumber.Replace(" ", string.Empty).Trim();
        }

        public async Task<string> GetBankBranchCodeAsync(string branchName)
        {
            if (string.IsNullOrWhiteSpace(branchName)) return default;
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetBankBranchCodeAsync)}.{branchName}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<string>(key);
                return cached;
            }

            var code = await _secMapper.GetBankBranchCodeAsync(branchName);
            var timespan = string.IsNullOrWhiteSpace(code) ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(5);
            await _cache.SetRecordAsync(key, code, timespan);
            return code;
        }

        public async Task<string> GetBankShortNameAsync(string bankCode)
        {
            if (string.IsNullOrWhiteSpace(bankCode)) return default;
            var key = $"{nameof(SecCacheMapper)}.{nameof(GetBankShortNameAsync)}.{bankCode}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<string>(key);
                return cached;
            }

            var code = await _secMapper.GetBankShortNameAsync(bankCode);
            var timespan = string.IsNullOrWhiteSpace(code) ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(5);
            await _cache.SetRecordAsync(key, code, timespan);
            return code;
        }

        public string GetWalletFlag(WalletType type)
        {
            return type switch
            {
                WalletType.Hot => "01",
                WalletType.Gas => "01",
                WalletType.Cold => "02",
                WalletType.Custodian => "03",
                _ => "99"
            };
        }
    }
}
