using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using WithdrawTicket = Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages.WithdrawTicket;

namespace Erx.Sec.Reports.Infrastructure.Apex
{
    internal class ApexCacheService : IApexService
    {
        private readonly IApexService _apexService;
        private readonly ICache _cache;
        private readonly ILogger _logger;
        private readonly IMySqlRepository _repository;

        public ApexCacheService(IApexService apexService, ICache cache, ILogger logger, IMySqlRepository repository)
        {
            _apexService = apexService;
            _cache = cache;
            _logger = logger;
            _repository = repository;
        }

        public async Task<ApexUserInfoResponse> GetUserInfoAsync(string oktaId)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetUserInfoAsync)}.{oktaId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<ApexUserInfoResponse>(key);
                return cached;
            }

            var value = await _apexService.GetUserInfoAsync(oktaId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<ApexAccount> GetApexAccountByIdAsync(int accountId)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetApexAccountByIdAsync)}.{accountId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<ApexAccount>(key);
                return cached;
            }

            var value = await _apexService.GetApexAccountByIdAsync(accountId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<string> GetApexAccountNameByIdAsync(int accountId)
        {
            var key = $"{nameof(ApexCacheService)}_{nameof(GetApexAccountNameByIdAsync)}";
            var dictionary = await _cache.GetRecordAsync<Dictionary<int, string>>(key);
            if (dictionary is null || !dictionary.ContainsKey(accountId))
            {
                dictionary = await _repository.GetAccountNamesDictionaryAsync();
                await _cache.SetRecordAsync(key, dictionary, TimeSpan.FromHours(1));
            }

            return dictionary.TryGetValue(accountId, out var id) ? id : default;
        }

        public async Task<ApexProduct> GetProductByIdAsync(int productId)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetProductByIdAsync)}.{productId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<ApexProduct>(key);
                return cached;
            }

            var products = await _repository.GetProductsAsync();
            var value = products.FirstOrDefault(e => e.Id == productId);
            if (value is null) return default;

            var result = new ApexProduct
            {
                ProductId = value.Id,
                DecimalPlaces = value.DecimalPlaces,
                IsDisabled = value.IsDisabled,
                Product = value.Symbol,
                ProductFullName = value.FullName,
                ProductType = value.ProductType,
                TickSize = value.TickSize
            };
            await _cache.SetRecordAsync(key, result, TimeSpan.FromMinutes(120));
            return result;
        }

        public async Task<List<ApexProduct>> GetProductsAsync(bool getDisabled = false)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetProductsAsync)}.{getDisabled}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<ApexProduct>>(key);
                return cached;
            }

            var value = await _apexService.GetProductsAsync(getDisabled);
            if (value is null || !value.Any()) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public Task<ApexGetLevel1> GetLevel1Async(int instrumentId)
        {
            return _apexService.GetLevel1Async(instrumentId);
        }

        public Task<DepositInfo> GetDepositInfoAsync(int accountId, int referenceId)
        {
            return _apexService.GetDepositInfoAsync(accountId, referenceId);
        }

        public Task<WithdrawTicket> GetWithdrawInfoAsync(int accountId, int referenceId)
        {
            return _apexService.GetWithdrawInfoAsync(accountId, referenceId);
        }

        public async Task<ApexInstrument> GetInstrumentByIdAsync(int instrumentId)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetInstrumentByIdAsync)}.{instrumentId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<ApexInstrument>(key);
                return cached;
            }

            var value = await _apexService.GetInstrumentByIdAsync(instrumentId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public async Task<List<ApexInstrument>> GetInstrumentsAsync()
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetInstrumentsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<ApexInstrument>>(key);
                return cached;
            }

            var value = await _apexService.GetInstrumentsAsync();
            if (value is null || !value.Any()) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public bool TryGetIpAddress(long orderIpAddress, out string ipAddress)
        {
            try
            {
                ipAddress = IPAddress.Parse(orderIpAddress.ToString()).ToString();
                if (ipAddress == "0.0.0.0")
                {
                    _logger.Warning("Invalid IP address: {IPAddress}", ipAddress);
                }
                return true;
            }
            catch (Exception)
            {
                ipAddress = null;
                return false;
            }
        }

        public async Task<List<ApexAccountInformation>> GetAccountsAsync(int startIndex, int limit)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetAccountsAsync)}.{startIndex}.{limit}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<ApexAccountInformation>>(key);
                return cached;
            }

            var value = await _apexService.GetAccountsAsync(startIndex, limit);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<List<ApexAccountInformation>> GetAllAccountsAsync(int limit = 100)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetAllAccountsAsync)}.{limit}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<ApexAccountInformation>>(key);
                return cached;
            }

            var value = await _apexService.GetAllAccountsAsync(limit);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public async Task<List<ApexAccountPosition>> GetAccountPositionsAsync(int accountId)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetAccountPositionsAsync)}.{accountId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<ApexAccountPosition>>(key);
                return cached;
            }

            var value = await _apexService.GetAccountPositionsAsync(accountId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public IAsyncEnumerable<List<Position>> GetAllAccountPositionsAsync(int limit = 100) =>
            _apexService.GetAllAccountPositionsAsync(limit);

        public async Task<List<AccountProviderInfo>> GetAccountProviderListAsync()
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetAccountProviderListAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<AccountProviderInfo>>(key);
                return cached;
            }

            var value = await _apexService.GetAccountProviderListAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }
    }
}
