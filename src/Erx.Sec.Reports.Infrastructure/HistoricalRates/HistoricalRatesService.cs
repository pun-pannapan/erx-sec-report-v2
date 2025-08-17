using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.ExchangeRate;
using Erx.Sec.Reports.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.HistoricalRates
{
    internal class HistoricalRatesService : IHistoricalRatesService
    {
        private readonly ISecRepository<DailyExchangeRate> _rateRepo;
        private readonly IDateTimeProvider _dateTimeProvider;

        public HistoricalRatesService(
            ISecRepository<DailyExchangeRate> rateRepo,
            IDateTimeProvider dateTimeProvider)
        {
            _rateRepo = rateRepo;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<HistoricalRate>> GetHistoricalRates(string token, DateTime from, DateTime to)
        {
            var fromThaiDate = from.ToString("yyyyMMdd");
            var toThaiDate = to.ToString("yyyyMMdd");
            var results = (await _rateRepo.QueryDefinitionAsync(e =>
                                e.Where(a => (a.Symbol1 == token || (a.Symbol1 == "USD" && a.Symbol2 == "THB"))
                                             && a.ThaiDate.CompareTo(fromThaiDate) >= 0
                                             && a.ThaiDate.CompareTo(toThaiDate) <= 0))).ToList();

            var rates = (from rate in results.Where(e => e.Symbol1 == token && e.Symbol2 == "THB")
                         select new HistoricalRate
                         {
                             Date = _dateTimeProvider.Parse(rate.ThaiDate),
                             Rate = rate.Rate
                         }).ToList();

            foreach (var rate in results.Where(e => e.Symbol1 == token && e.Symbol2 != "THB"))
            {
                if (rates.Exists(e => e.Date == _dateTimeProvider.Parse(rate.ThaiDate)))
                    continue;

                var usdThbRate = results.FirstOrDefault(e => e.Symbol1 == "USD"
                                                             && e.Symbol2 == "THB"
                                                             && e.ThaiDate == rate.ThaiDate) ?? default;
                rates.Add(new HistoricalRate
                {
                    Date = _dateTimeProvider.Parse(rate.ThaiDate),
                    Rate = usdThbRate is null ? rate.Rate : rate.Rate * usdThbRate.Rate
                });
            }
            return rates;
        }
    }
}
