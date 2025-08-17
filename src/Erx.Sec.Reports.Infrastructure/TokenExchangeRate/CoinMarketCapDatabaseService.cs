using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Infrastructure.TokenExchangeRate
{
    internal class CoinMarketCapDatabaseService : ITokenExchangeRateService
    {
        private readonly ISecRepository<DailyExchangeRate> _repository;
        private readonly ITokenExchangeRateService _tokenExchangeRateService;

        public CoinMarketCapDatabaseService(
            ISecRepository<DailyExchangeRate> repository,
            ITokenExchangeRateService tokenExchangeRateService)
        {
            _repository = repository;
            _tokenExchangeRateService = tokenExchangeRateService;
        }

        public async Task<List<DailyExchangeRate>> GetExchangeRateAgainstUsdAsync(DateTime datetime, params string[] tokens)
        {
            if (!tokens.Any()) return new List<DailyExchangeRate>();
            var localCurrencies = tokens.Select(e => $"{e.ToUpperInvariant()}USD").ToArray();

            var query = await _repository.QueryAsync(e =>
                e.ThaiDate == datetime.ToString("yyyyMMdd") && localCurrencies.Any(ex => ex == e.Id));

            var result = query.ToList();
            if (result.Any() && result.Count == tokens.Length)
            {
                return result;
            }
            result = await _tokenExchangeRateService.GetExchangeRateAgainstUsdAsync(datetime, tokens);
            return result;
        }
    }
}
