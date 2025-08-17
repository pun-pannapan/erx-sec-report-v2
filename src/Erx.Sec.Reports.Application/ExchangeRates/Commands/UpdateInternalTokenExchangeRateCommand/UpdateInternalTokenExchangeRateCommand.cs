using Erx.Sec.Reports.Application.ExchangeRates.Queries.InternalTokenExchangeRateQuery;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ExchangeRates.Commands.UpdateInternalTokenExchangeRateCommand
{
    public class UpdateInternalTokenExchangeRateCommand : IRequest
    {
        public string[] Tokens { get; set; }
        public DateTime? ThaiDateTime { get; set; }
    }

    internal class UpdateInternalExchangeRateCommandHandler : AsyncRequestHandler<UpdateInternalTokenExchangeRateCommand>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecRepository<DailyExchangeRate> _repository;
        private readonly IMediator _mediator;

        public UpdateInternalExchangeRateCommandHandler(
            IDateTimeProvider dateTimeProvider,
            ISecRepository<DailyExchangeRate> repository,
            IMediator mediator)
        {
            _dateTimeProvider = dateTimeProvider;
            _repository = repository;
            _mediator = mediator;
        }

        protected override async Task Handle(UpdateInternalTokenExchangeRateCommand request, CancellationToken cancellationToken)
        {
            var datetime = request.ThaiDateTime ?? _dateTimeProvider.ThaiTime.AddDays(-1);
            var exchangeRates = await _mediator.Send(new InternalTokenExchangeRateQuery
            {
                Tokens = request.Tokens,
                ThaiDateTime = datetime
            }, cancellationToken);

            var existingRates = (await _repository.QueryDefinitionAsync(
                q => q.Where(e => e.ThaiDate == datetime.ToString("yyyyMMdd") && e.IsFromInternal),
                cancellationToken)).ToList();
            var createDateTime = _dateTimeProvider.UtcNow;

            var updatingRates = exchangeRates.Where(e => existingRates.Any(ex => ex.Id == e.Id))
                .Select(e => new DailyExchangeRate
                {
                    Id = e.Id,
                    ThaiDate = datetime.ToString("yyyyMMdd"),
                    CreatedDateTime = createDateTime,
                    Rate = e.Rate,
                    Symbol1 = e.Symbol1,
                    Symbol2 = "THB",
                    IsFromInternal = true
                }).ToArray();
            await _repository.UpdateEntityAsync(updatingRates);

            var newRates = exchangeRates.Where(e => existingRates.All(ex => ex.Id != e.Id))
                .Select(e => new DailyExchangeRate
                {
                    Id = e.Id,
                    ThaiDate = datetime.ToString("yyyyMMdd"),
                    CreatedDateTime = createDateTime,
                    Rate = e.Rate,
                    Symbol1 = e.Symbol1,
                    Symbol2 = "THB",
                    IsFromInternal = true
                }).ToArray();
            await _repository.CreateEntityAsync(newRates);
        }
    }
}
