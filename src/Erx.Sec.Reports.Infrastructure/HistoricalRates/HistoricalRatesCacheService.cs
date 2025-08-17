using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.ExchangeRate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.HistoricalRates
{
    internal class HistoricalRatesCacheService : IHistoricalRatesService
    {
        private readonly ICache _cache;
        private readonly IHistoricalRatesService _historicalRatesService;

        public HistoricalRatesCacheService(
            ICache cache,
            IHistoricalRatesService historicalRatesService)
        {
            _cache = cache;
            _historicalRatesService = historicalRatesService;
        }

        public async Task<List<HistoricalRate>> GetHistoricalRates(string token, DateTime from, DateTime to)
        {
            var rates = new List<HistoricalRate>();
            var keyPrefix = $"{nameof(HistoricalRatesCacheService)}.{nameof(GetHistoricalRates)}.{token}";
            var keys = Enumerable.Range(0, (to - from).Days + 1).Select(d => $"{keyPrefix}.{from.AddDays(d):yyyyMMdd}").ToList();
            rates.AddRange(await _cache.GetRecordsAsync<HistoricalRate>(keys.ToArray()));

            if (rates.Count == keys.Count) return rates;

            var ratesFromDb = await _historicalRatesService.GetHistoricalRates(token, from, to);
            foreach (var value in ratesFromDb.Where(e => !rates.Select(a => a.Date).Contains(e.Date)))
            {
                var key = $"{keyPrefix}.{value.Date:yyyyMMdd}";

                if (await _cache.KeyExistsAsync(key)) continue;

                await _cache.SetRecordAsync(key, value, TimeSpan.FromDays(1));
                rates.Add(value);
            }
            return rates;
        }
    }
}
