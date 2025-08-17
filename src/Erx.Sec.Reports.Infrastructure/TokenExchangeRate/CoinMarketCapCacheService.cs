using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Infrastructure.TokenExchangeRate
{
    internal class CoinMarketCapCacheService : ITokenExchangeRateService
    {
        private readonly ICache _cache;
        private readonly ITokenExchangeRateService _tokenExchangeRateService;

        public CoinMarketCapCacheService(ICache cache, ITokenExchangeRateService tokenExchangeRateService)
        {
            _cache = cache;
            _tokenExchangeRateService = tokenExchangeRateService;
        }

        public async Task<List<DailyExchangeRate>> GetExchangeRateAgainstUsdAsync(DateTime datetime, params string[] tokens)
        {
            if (!tokens.Any()) return new List<DailyExchangeRate>();
            var key = $"{nameof(CoinMarketCapCacheService)}.{nameof(GetExchangeRateAgainstUsdAsync)}.{datetime:yyyyMMdd}";
            var rates = new List<DailyExchangeRate>();
            var cached = new List<DailyExchangeRate>();
            var localCurrencies = tokens.Select(e => $"{e.ToUpperInvariant()}USD").ToArray();
            if (await _cache.KeyExistsAsync(key))
            {
                cached = await _cache.GetRecordAsync<List<DailyExchangeRate>>(key);
                var cacheRates = localCurrencies.Select(c => cached.FirstOrDefault(e => e.Id == c))
                    .Where(rate => rate is not null);
                rates.AddRange(cacheRates);

                if (rates.Count == tokens.Length) return rates;
            }

            rates = await _tokenExchangeRateService.GetExchangeRateAgainstUsdAsync(datetime, tokens);
            var uncachedRates = rates.Where(e => cached.All(c => c.Id != e.Id)).ToList();
            cached.AddRange(uncachedRates);
            await _cache.SetRecordAsync(key, cached, TimeSpan.FromMinutes(10));
            return rates;
        }
    }
}
