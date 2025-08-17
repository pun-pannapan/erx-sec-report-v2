using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Microsoft.Extensions.Configuration;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class SecMasterData : ISecMasterData
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ICache _cache;
        private readonly IJsonSerializer _jsonSerializer;

        public SecMasterData(IHttpClientFactory httpClientFactory, IConfiguration configuration, ICache cache, IJsonSerializer jsonSerializer)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _cache = cache;
            _jsonSerializer = jsonSerializer;
        }

        public async Task<List<SecDigitalAssetAndCurrency>> GetSecDigitalAssetAndCurrenciesAsync()
        {
            var key = $"{nameof(SecMasterData)}.{nameof(GetSecDigitalAssetAndCurrenciesAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<List<SecDigitalAssetAndCurrency>>(key, TimeSpan.FromMinutes(10));
            }

            var url = _configuration["Sec:MasterData:DigitalAssets"];
            var data = await DownloadContentAsync<SecDigitalAssetAndCurrency>(url);
            var timespan = data is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, data, timespan);
            return data;
        }

        public async Task<List<Country>> GetCountriesAsync()
        {
            var key = $"{nameof(SecMasterData)}.{nameof(GetCountriesAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<List<Country>>(key);
            }

            var url = _configuration["Sec:MasterData:Countries"];
            var data = await DownloadContentAsync<Country>(url);
            var timespan = data is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, data, timespan);
            return data;
        }

        public async Task<List<CountryMapping>> GetCountryMappingAsync()
        {
            var key = $"{nameof(SecMasterData)}.{nameof(GetCountryMappingAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<List<CountryMapping>>(key);
            }
            var url = _configuration["Sec:MasterData:CountryMapping"];
            var data = await DownloadContentAsync<CountryMapping>(url);
            var timespan = data is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, data, timespan);
            return data;
        }

        public async Task<List<SecNationality>> GetNationalitiesAsync()
        {
            var key = $"{nameof(SecMasterData)}.{nameof(GetNationalitiesAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<List<SecNationality>>(key);
            }
            var url = _configuration["Sec:MasterData:Nationalities"];
            var data = await DownloadContentAsync<SecNationality>(url);
            var timespan = data is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, data, timespan);
            return data;
        }

        public async Task<List<Location>> GetLocationsAsync()
        {
            var key = $"{nameof(SecMasterData)}.{nameof(GetLocationsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<List<Location>>(key);
            }
            var url = _configuration["Sec:MasterData:Locations"];
            var data = await DownloadContentAsync<Location>(url);
            var timespan = data is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, data, timespan);
            return data;
        }

        public async Task<List<MasterBank>> GetBanksAsync()
        {
            var key = $"{nameof(SecMasterData)}.{nameof(GetBanksAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<List<MasterBank>>(key);
            }
            var url = _configuration["Sec:MasterData:Banks"];
            var data = await DownloadContentAsync<MasterBank>(url);
            var timespan = data is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, data, timespan);
            return data;
        }

        public async Task<List<MasterBankBranch>> GetBankBranchesAsync()
        {
            var key = $"{nameof(SecMasterData)}.{nameof(GetBankBranchesAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<List<MasterBankBranch>>(key);
            }
            var url = _configuration["Sec:MasterData:BankBranches"];
            var data = await DownloadContentAsync<MasterBankBranch>(url);
            var timespan = data is null ? TimeSpan.FromMinutes(1) : TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, data, timespan);
            return data;
        }

        private async Task<List<T>> DownloadContentAsync<T>(string url)
        {
            using var client = _httpClientFactory.CreateClient();
            var json = await client.GetStringAsync(url);
            if (string.IsNullOrWhiteSpace(json)) return default;

            var data = _jsonSerializer.Deserialize<List<T>>(json);
            return data;
        }
    }
}
