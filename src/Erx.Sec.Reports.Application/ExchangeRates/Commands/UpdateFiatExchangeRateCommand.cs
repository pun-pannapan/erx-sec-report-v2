using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using MediatR;

namespace Erx.Sec.Reports.Application.ExchangeRates.Commands
{
    public class UpdateFiatExchangeRateCommand : IRequest
    {
        public string[] Currencies { get; set; }
    }

    internal class UpdateFiatExchangeRateCommandHandler : AsyncRequestHandler<UpdateFiatExchangeRateCommand>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecRepository<DailyExchangeRate> _repository;
        private readonly IBotExchangeRateService _botExchangeRateService;

        public UpdateFiatExchangeRateCommandHandler(
            IDateTimeProvider dateTimeProvider,
            ISecRepository<DailyExchangeRate> repository,
            IBotExchangeRateService botExchangeRateService)
        {
            _dateTimeProvider = dateTimeProvider;
            _repository = repository;
            _botExchangeRateService = botExchangeRateService;
        }

        protected override async Task Handle(UpdateFiatExchangeRateCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.ThaiTime.AddDays(-1);
            var currencies = await _botExchangeRateService.GetUsdExchangeRateAgainstThaiBahtAsync(datetime);

            var existingQuery = await _repository.QueryDefinitionAsync(
                q => q.Where(e => e.ThaiDate == datetime.ToString("yyyyMMdd")),
                cancellationToken);
            var ids = existingQuery.Select(e => e.Id).ToList();
            var createDateTime = _dateTimeProvider.UtcNow;
            var updatingCurrencies = currencies.Where(e => ids.All(ex => ex != e.Id))
                .Select(e => new DailyExchangeRate
                {
                    Id = e.Id,
                    ThaiDate = datetime.ToString("yyyyMMdd"),
                    CreatedDateTime = createDateTime,
                    Rate = e.Rate,
                    Symbol1 = e.Symbol1,
                    Symbol2 = e.Symbol2
                }).ToArray();
            await _repository.CreateEntityAsync(updatingCurrencies);
        }
    }
}
