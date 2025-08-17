using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Infrastructure.BotExchangeRate
{
    internal class BotExchangeRateDatabaseService : IBotExchangeRateService
    {
        private readonly ISecRepository<DailyExchangeRate> _repository;
        private readonly IBotExchangeRateService _botExchangeRateService;

        public BotExchangeRateDatabaseService(
            ISecRepository<DailyExchangeRate> repository,
            IBotExchangeRateService botExchangeRateService)
        {
            _repository = repository;
            _botExchangeRateService = botExchangeRateService;
        }

        public async Task<List<DailyExchangeRate>> GetUsdExchangeRateAgainstThaiBahtAsync(DateTime datetime)
        {
            var query = await _repository.QueryAsync(e => e.Id == "USDTHB" && e.ThaiDate == datetime.ToString("yyyyMMdd"));
            var result = query.ToList();
            if (result.Any())
            {
                return result;
            }
            result = await _botExchangeRateService.GetUsdExchangeRateAgainstThaiBahtAsync(datetime);
            return result;
        }

        public async Task<List<DailyExchangeRate>> GetExchangeRateAgainstThaiBahtAsync(DateTime datetime, params string[] currencies)
        {
            if (!currencies.Any()) return new List<DailyExchangeRate>();
            var localCurrencies = currencies.Select(e => $"{e.ToUpperInvariant()}THB").ToArray();

            var query = await _repository.QueryAsync(e =>
                e.ThaiDate == datetime.ToString("yyyyMMdd") && localCurrencies.Any(ex => ex == e.Id));

            var result = query.ToList();
            if (result.Any() && result.Count == currencies.Length)
            {
                return result;
            }
            result = await _botExchangeRateService.GetExchangeRateAgainstThaiBahtAsync(datetime, currencies);
            return result;
        }
    }
}
