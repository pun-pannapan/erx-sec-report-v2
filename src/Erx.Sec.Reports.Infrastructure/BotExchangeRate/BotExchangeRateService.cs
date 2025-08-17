using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Infrastructure.DataTransferObjects;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.BotExchangeRate
{
    internal class BotExchangeRateService : IBotExchangeRateService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly ILogger _logger;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ICache _cache;

        public BotExchangeRateService(
            IHttpClientFactory clientFactory,
            IJsonSerializer jsonSerializer,
            ILogger logger,
            IDateTimeProvider dateTimeProvider, ICache cache)
        {
            _clientFactory = clientFactory;
            _jsonSerializer = jsonSerializer;
            _logger = logger;
            _dateTimeProvider = dateTimeProvider;
            _cache = cache;
        }

        public async Task<List<DailyExchangeRate>> GetUsdExchangeRateAgainstThaiBahtAsync(DateTime datetime)
        {
            var exchangeRate = await GetUsdExchangeRateAsync(datetime);
            var rate = exchangeRate?.Result.Data.DataDetail.FirstOrDefault();
            if (rate is not null && decimal.TryParse(rate.Rate, out var r))
                return new List<DailyExchangeRate>
                {
                    new DailyExchangeRate
                    {
                        Id = "USDTHB",
                        Rate = r,
                        Symbol1 = "USD",
                        Symbol2 = "THB",
                        ThaiDate = rate.Period,
                        CreatedDateTime = _dateTimeProvider.UtcNow
                    }
                };
            var previousDateTime = datetime.AddDays(-1);
            return await GetUsdExchangeRateAgainstThaiBahtAsync(previousDateTime);
        }

        public async Task<List<DailyExchangeRate>> GetExchangeRateAgainstThaiBahtAsync(DateTime datetime, params string[] currencies)
        {
            if (!currencies.Any()) return new List<DailyExchangeRate>();
            currencies = currencies.Select(e => e.ToUpperInvariant()).ToArray();
            var exchangeRates = await GetMultipleExchangeRateAsync(datetime);
            if (exchangeRates is null)
            {
                return new List<DailyExchangeRate>();
            }

            if (exchangeRates.Result.Data.Details.Any(e => e.Period == DateTime.MinValue))
            {
                var previousDateTime = datetime.AddDays(-1);
                return await GetExchangeRateAgainstThaiBahtAsync(previousDateTime, currencies);
            }

            var rates = new List<DailyExchangeRate>();
            foreach (var currency in currencies)
            {
                var rate = exchangeRates.Result.Data.Details.FirstOrDefault(e => string.Equals(e.CurrencyId, currency, StringComparison.InvariantCultureIgnoreCase));
                if (rate is null)
                {
                    _logger.Warning("{Currency} was not found", currency);
                    continue;
                }
                rates.Add(new DailyExchangeRate
                {
                    Id = $"{currency}THB",
                    Rate = rate.BuyingTransfer,
                    Symbol1 = currency,
                    Symbol2 = "THB",
                    ThaiDate = rate.Period.ToString("yyyyMMdd"),
                    CreatedDateTime = _dateTimeProvider.UtcNow
                });
            }

            return rates;
        }

        private async Task<BotUsdExchangeRateResponse> GetUsdExchangeRateAsync(DateTime datetime)
        {
            var key = $"{nameof(BotExchangeRateService)}.{nameof(GetMultipleExchangeRateAsync)}.{datetime:yyyyMMdd}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<BotUsdExchangeRateResponse>(key);
            }

            using var client = _clientFactory.CreateClient("BotExchange");
            var uri = $"bot/public/Stat-ReferenceRate/v2/DAILY_REF_RATE/?start_period={datetime:yyyy-MM-dd}&end_period={datetime:yyyy-MM-dd}";
            var response = await client.GetAsync(uri);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var exchangeRates = _jsonSerializer.Deserialize<BotUsdExchangeRateResponse>(json);
            _logger.ForContext("URI", uri)
                .ForContext("Response", json)
                .ForContext("Obj", exchangeRates)
                .Information("Exchange rates");
            await _cache.SetRecordAsync(key, exchangeRates, TimeSpan.FromMinutes(5));
            return exchangeRates;
        }

        private async Task<BotMultipleExchangeRateResponse> GetMultipleExchangeRateAsync(DateTime datetime)
        {
            var key = $"{nameof(BotExchangeRateService)}.{nameof(GetMultipleExchangeRateAsync)}.{datetime:yyyyMMdd}";
            if (await _cache.KeyExistsAsync(key))
            {
                return await _cache.GetRecordAsync<BotMultipleExchangeRateResponse>(key);
            }

            using var client = _clientFactory.CreateClient("BotExchange");
            var uri = $"bot/public/Stat-ExchangeRate/v2/DAILY_AVG_EXG_RATE/?start_period={datetime:yyyy-MM-dd}&end_period={datetime:yyyy-MM-dd}";
            var response = await client.GetAsync(uri);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var exchangeRates = _jsonSerializer.Deserialize<BotMultipleExchangeRateResponse>(json);
            await _cache.SetRecordAsync(key, exchangeRates, TimeSpan.FromMinutes(5));
            return exchangeRates;
        }
    }
}
