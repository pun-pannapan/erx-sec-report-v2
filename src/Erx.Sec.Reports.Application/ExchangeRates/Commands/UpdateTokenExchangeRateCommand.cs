using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using MediatR;

namespace Erx.Sec.Reports.Application.ExchangeRates.Commands
{
    public class UpdateTokenExchangeRateCommand : IRequest
    {
        public string[] Tokens { get; set; }
    }

    internal class UpdateTokenExchangeRateCommandHandler : AsyncRequestHandler<UpdateTokenExchangeRateCommand>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecRepository<DailyExchangeRate> _repository;
        private readonly ITokenExchangeRateService _tokenExchangeRateService;

        public UpdateTokenExchangeRateCommandHandler(
            IDateTimeProvider dateTimeProvider,
            ISecRepository<DailyExchangeRate> repository,
            ITokenExchangeRateService tokenExchangeRateService)
        {
            _dateTimeProvider = dateTimeProvider;
            _repository = repository;
            _tokenExchangeRateService = tokenExchangeRateService;
        }

        protected override async Task Handle(UpdateTokenExchangeRateCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.ThaiTime.AddDays(-1);
            var currencies = await _tokenExchangeRateService.GetExchangeRateAgainstUsdAsync(datetime, request.Tokens);

            var existingQuery = await _repository.QueryDefinitionAsync(
                q => q.Where(e => e.ThaiDate == datetime.ToString("yyyyMMdd")),
                cancellationToken);
            var ids = existingQuery.Select(e => e.Id).ToList();
            var createDateTime = _dateTimeProvider.UtcNow;
            var newExchangeRates = currencies.Where(e => ids.All(ex => ex != e.Id))
                .Select(e => new DailyExchangeRate
                {
                    Id = e.Id,
                    ThaiDate = datetime.ToString("yyyyMMdd"),
                    CreatedDateTime = createDateTime,
                    Rate = e.Rate,
                    Symbol1 = e.Symbol1,
                    Symbol2 = e.Symbol2,
                    MarketCap = e.MarketCap
                }).ToArray();
            await _repository.CreateEntityAsync(newExchangeRates);

            var updatedExchangeRates = currencies.Where(e => ids.Any(ex => ex == e.Id))
                .Select(e => new DailyExchangeRate
                {
                    Id = e.Id,
                    ThaiDate = datetime.ToString("yyyyMMdd"),
                    CreatedDateTime = createDateTime,
                    Rate = e.Rate,
                    Symbol1 = e.Symbol1,
                    Symbol2 = e.Symbol2,
                    MarketCap = e.MarketCap
                }).ToArray();
            await _repository.UpdateEntityAsync(updatedExchangeRates);
        }
    }
}
