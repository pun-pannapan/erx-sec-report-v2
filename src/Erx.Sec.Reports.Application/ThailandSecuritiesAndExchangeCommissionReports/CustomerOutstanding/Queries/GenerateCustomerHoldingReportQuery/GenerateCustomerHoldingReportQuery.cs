using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GenerateCustomerHoldingReportQuery
{
    public class GenerateCustomerHoldingReportQuery : IRequest<List<GenerateCustomerHoldingReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class GenerateCustomerHoldingReportQueryHandler : IRequestHandler<GenerateCustomerHoldingReportQuery, List<GenerateCustomerHoldingReportQueryResult>>
    {
        private readonly ISecRepository<DailyExchangeRate> _exchangeRatesRepository;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GenerateCustomerHoldingReportQueryHandler(
            ISecRepository<DailyExchangeRate> exchangeRatesRepository,
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _exchangeRatesRepository = exchangeRatesRepository;
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<GenerateCustomerHoldingReportQueryResult>> Handle(GenerateCustomerHoldingReportQuery request, CancellationToken cancellationToken)
        {
            var d = _dateTimeProvider.Parse(request.DateTime);
            var datetime = new DateTime(d.Year, d.Month, 1).AddMonths(1).AddDays(-1);
            var exchangeRates = await GetExchangeRatesAsync(datetime, cancellationToken);
            var productDecimalPlaces = (await _mySqlRepository.GetProductsAsync())
                .ToDictionary(k => k.Id, v => v.DecimalPlaces);

            var accounts =
                from a in await _mySqlRepository.GetAccountPositionsAsync(datetime.AddDays(1).AddHours(-7))
                group a by a.AccountName
                into account
                orderby account.Key
                select account;

            var assets =
                (from k in accounts
                 select new GenerateCustomerHoldingReportQueryResult
                 {
                     Id = k.Key,
                     DateTime = datetime.ToString("yyyy-MM-dd"),
                     Assets =
                         from v in k
                         let rate = exchangeRates.TryGetValue(v.Symbol, out var r) ? r : 0
                         let decimalPlaces = productDecimalPlaces.TryGetValue(v.ProductId, out var d) ? d : 0
                         select new Asset
                         {
                             Balance = v.Amount,
                             Credit = v.CreditAmount,
                             Debit = v.DebitAmount,
                             ExchangeRate = rate,
                             ProductId = v.ProductId,
                             Symbol = v.Symbol,
                             DecimalPlaces = decimalPlaces
                         }
                 }).ToList();
            return assets;
        }

        private async Task<Dictionary<string, decimal>> GetExchangeRatesAsync(DateTime datetime, CancellationToken token)
        {
            var queryDate = datetime.ToString("yyyyMMdd");
            var rates = (await _exchangeRatesRepository.QueryDefinitionAsync(e => e.Where(
                f => f.ThaiDate == queryDate), token)).ToList();
            var result = new Dictionary<string, decimal>
            {
                { "THB", 1m },
                { "USD", rates.FirstOrDefault(e => e.Id == "USDTHB")?.Rate ?? 0 }
            };

            foreach (var rate in rates.Where(e => e.IsFromInternal))
            {
                result.TryAdd(rate.Symbol1, rate.Rate);
            }

            var externalExchangeRate =
                from r in rates
                let usdToThb = result.TryGetValue("USD", out var c) ? c : 0
                let rate = r.Id != "USDTHB" && r.Symbol2 != "THB" ? r.Rate * usdToThb : r.Rate
                select new
                {
                    Symbol = r.Symbol1,
                    Rate = rate
                };

            foreach (var rate in externalExchangeRate)
            {
                result.TryAdd(rate.Symbol, rate.Rate);
            }

            return result;
        }
    }
}
