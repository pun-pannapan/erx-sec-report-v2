using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Infrastructure.BotExchangeRate
{
    internal class BotExchangeRateCacheService : IBotExchangeRateService
    {
        private readonly ICache _cache;
        private readonly IBotExchangeRateService _botExchangeRateService;

        public BotExchangeRateCacheService(ICache cache, IBotExchangeRateService botExchangeRateService)
        {
            _cache = cache;
            _botExchangeRateService = botExchangeRateService;
        }

        public async Task<List<DailyExchangeRate>> GetUsdExchangeRateAgainstThaiBahtAsync(DateTime datetime)
        {
            var key = $"{nameof(BotExchangeRateCacheService)}.{nameof(GetUsdExchangeRateAgainstThaiBahtAsync)}.{datetime:yyyyMMdd}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<DailyExchangeRate>>(key);
                return cached;
            }

            var rates = await _botExchangeRateService.GetUsdExchangeRateAgainstThaiBahtAsync(datetime);
            await _cache.SetRecordAsync(key, rates, TimeSpan.FromHours(6));
            return rates;
        }

        public async Task<List<DailyExchangeRate>> GetExchangeRateAgainstThaiBahtAsync(DateTime datetime, params string[] currencies)
        {
            if (!currencies.Any()) return new List<DailyExchangeRate>();
            var key = $"{nameof(BotExchangeRateCacheService)}.{nameof(GetExchangeRateAgainstThaiBahtAsync)}.{datetime:yyyyMMdd}";
            var rates = new List<DailyExchangeRate>();
            var cached = new List<DailyExchangeRate>();
            var localCurrencies = currencies.Select(e => $"{e.ToUpperInvariant()}THB").ToArray();
            if (await _cache.KeyExistsAsync(key))
            {
                cached = await _cache.GetRecordAsync<List<DailyExchangeRate>>(key);
                var cacheRates = localCurrencies.Select(c => cached.FirstOrDefault(e => e.Id == c))
                    .Where(rate => rate is not null);
                rates.AddRange(cacheRates);

                if (rates.Count == currencies.Length) return rates;
            }

            rates = await _botExchangeRateService.GetExchangeRateAgainstThaiBahtAsync(datetime, currencies);
            var uncachedRates = rates.Where(e => cached.All(c => c.Id != e.Id)).ToList();
            cached.AddRange(uncachedRates);
            await _cache.SetRecordAsync(key, cached, TimeSpan.FromHours(6));
            return rates;
        }
    }
}
