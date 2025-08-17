using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Infrastructure.DataTransferObjects;
using Serilog;

namespace Erx.Sec.Reports.Infrastructure.TokenExchangeRate
{
    internal class CoinMarketCapService : ITokenExchangeRateService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly ILogger _logger;
        private readonly ICache _cache;

        public CoinMarketCapService(
            IHttpClientFactory clientFactory,
            IJsonSerializer jsonSerializer,
            IDateTimeProvider dateTimeProvider,
            ILogger logger,
            ICache cache)
        {
            _clientFactory = clientFactory;
            _jsonSerializer = jsonSerializer;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
            _cache = cache;
        }

        public async Task<List<DailyExchangeRate>> GetExchangeRateAgainstUsdAsync(DateTime datetime, params string[] tokens)
        {
            if (!tokens.Any()) return new List<DailyExchangeRate>();
            tokens = tokens.Select(e => e.ToUpperInvariant()).ToArray();
            var exchangeRates = await GetResponseAsync();
            var rates = new List<DailyExchangeRate>();
            foreach (var token in tokens)
            {
                var rate = exchangeRates.Data.FirstOrDefault(e => e.Symbol == token);
                if (rate is null || !rate.Quote.TryGetValue("USD", out var quote))
                {
                    _logger.Warning("{Token} was not found", token);
                    continue;
                }

                rates.Add(new DailyExchangeRate
                {
                    Id = $"{token}USD",
                    Rate = quote.Price,
                    Symbol1 = token,
                    Symbol2 = "USD",
                    ThaiDate = datetime.ToString("yyyyMMdd"),
                    CreatedDateTime = _dateTimeProvider.UtcNow,
                    MarketCap = quote.MarketCap
                });
            }

            return rates;
        }

        private async Task<CoinMarketCryptoCurrencyListingResponse> GetResponseAsync()
        {
            var key = $"{nameof(CoinMarketCapService)}.{nameof(GetResponseAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<CoinMarketCryptoCurrencyListingResponse>(key);
            }

            using var client = _clientFactory.CreateClient("CoinMarketCap");
            using var response = await client.GetAsync("v1/cryptocurrency/listings/latest?limit=1000&convert=USD");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var exchangeRates = _jsonSerializer.Deserialize<CoinMarketCryptoCurrencyListingResponse>(json);
            await _cache.SetRecordAsync(key, exchangeRates, TimeSpan.FromMinutes(5));
            return exchangeRates;
        }
    }
}
