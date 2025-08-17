using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.SecConfiguration
{
    public class SecCacheConfiguration : ISecConfiguration
    {
        private readonly ICache _cache;
        private readonly ISecConfiguration _configuration;
        private readonly ILogger _logger;

        public SecCacheConfiguration(ICache cache, ISecConfiguration configuration, ILogger logger)
        {
            _cache = cache;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<List<string>> GetTypeAsync()
        {
            var key = $"{nameof(SecCacheConfiguration)}.{nameof(GetTypeAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<string>>(key);
                return cached;
            }

            var query = await _configuration.GetTypeAsync();
            var config = query.ToList();
            var timespan = TimeSpan.FromMinutes(10);
            if (!config.Any())
            {
                _logger.Warning("Configuration type not found");
                timespan = TimeSpan.FromMinutes(5);
            }
            await _cache.SetRecordAsync(key, config, timespan);
            return config;
        }

        public async Task<List<Configuration>> GetAsync(string type)
        {
            var key = $"{nameof(SecCacheConfiguration)}.{type}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<Configuration>>(key);
                return cached;
            }

            var config = await _configuration.GetAsync(type);
            var timespan = TimeSpan.FromMinutes(10);
            if (config is null || !config.Any())
            {
                _logger.Warning("Configuration type not found: {Type}", type);
                timespan = TimeSpan.FromMinutes(5);
            }
            await _cache.SetRecordAsync(key, config?.AsEnumerable(), timespan);
            return config;
        }

        public async Task CreateAsync(string type, string value, string description)
        {
            await _configuration.CreateAsync(type, value, description);
            var key = $"{nameof(SecCacheConfiguration)}.{type}";
            await _cache.RemoveAsync(key);
        }

        public async Task UpdateAsync(Configuration config)
        {
            await _configuration.UpdateAsync(config);
            var key = $"{nameof(SecCacheConfiguration)}.{config.Type}";
            await _cache.RemoveAsync(key);
        }

        public async Task DeleteAsync(string id, string type)
        {
            await _configuration.DeleteAsync(id, type);
            var key = $"{nameof(SecCacheConfiguration)}.{type}";
            await _cache.RemoveAsync(key);
        }

        public async Task<List<Configuration>> GetExcludedInvestorIdsAsync()
        {
            const string type = "ExcludedInvestorIds";
            return (await GetAsync(type)).ToList();
        }

        public async Task<List<Configuration>> GetExcludedAccountIdsAsync()
        {
            const string type = "ExcludedAccountIds";
            return (await GetAsync(type)).ToList();
        }

        public async Task<List<Configuration>> GetExchangeRateEmailListAsync()
        {
            const string type = "ExchangeRateEmails";
            return (await GetAsync(type)).ToList();
        }

        public async Task<List<Configuration>> GetDailyOutstandingEmailListAsync()
        {
            const string type = "DailyOutstandingEmails";
            return (await GetAsync(type)).ToList();
        }

        public async Task<List<Configuration>> GetDailyTradeConfirmationResultListAsync()
        {
            const string type = "DailyTradeConfirmationResult";
            return (await GetAsync(type)).ToList();
        }

        public async Task<string> GetRemarketerInvestorIdAsync()
        {
            const string type = "RemarketerInvestorId";
            var query = await GetAsync(type);
            var id = query.FirstOrDefault();
            return id?.Value;
        }

        public async Task<List<string>> GetWalletIssuersAsync(string productName)
        {
            const string type = "WalletIssuers";
            var query = await GetAsync(type);
            var config = query?.FirstOrDefault(e => e.Description == productName);
            if (config is null)
            {
                throw new ArgumentNullException($"{productName} has no wallet issuer");
            }
            var issuers = config.Value.Split(",").ToList();
            return !issuers.Any() ? default : issuers;
        }
    }
}
