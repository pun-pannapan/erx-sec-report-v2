using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands
{
    public class CreateIdentificationReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class CreateIdentificationReportCommandHandler : AsyncRequestHandler<CreateIdentificationReportCommand>
    {
        private readonly IExchangeRepository<Investor> _repository;
        private readonly ISecRepository<Domain.Models.Identification> _secRepository;
        private readonly ISecConfiguration _configuration;
        private readonly IMediator _mediator;

        public CreateIdentificationReportCommandHandler(
            IExchangeRepository<Investor> repository,
            ISecRepository<Domain.Models.Identification> secRepository,
            ISecConfiguration configuration,
            IMediator mediator)
        {
            _repository = repository;
            _secRepository = secRepository;
            _configuration = configuration;
            _mediator = mediator;
        }

        protected override async Task Handle(CreateIdentificationReportCommand request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var fromDateTime = new DateTime(datetime.Year, datetime.Month, 1).AddHours(-7);
            var toDateTime = fromDateTime.AddMonths(1);

            var excludedList = await _configuration.GetExcludedInvestorIdsAsync();
            var report = _repository.QueryDefinitionAsyncEnumerable(e => e.Where(
                    f => f.AccountOpenedDate != null &&
                         f.AccountClosedDate == null &&
                         f.IsSubmitConfirmed &&
                         !f.IsRejectEmailSent),
                cancellationToken);
            await foreach (var chunk in report.WithCancellation(cancellationToken))
            {
                var investors = chunk.Where(e =>
                    e.AccountOpenedDate!.Value.UtcDateTime >= fromDateTime &&
                    e.AccountOpenedDate!.Value.UtcDateTime < toDateTime &&
                    excludedList.All(ex => e.Id != ex.Value));

                foreach (var investor in investors)
                {
                    if (excludedList.Any(ex => investor.Id == ex.Value)) continue;
                    var data = await _mediator.Send(new MapIdentityCommand
                    {
                        ReportDate = investor.AccountOpenedDate!.Value.UtcDateTime.AddHours(7),
                        IsUpdate = false,
                        Investor = investor
                    }, cancellationToken);

                    var currentDataQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(
                            f => f.SecReportDate == data.SecReportDate && f.CustomerCode == data.CustomerCode),
                        cancellationToken);
                    var currentData = currentDataQuery.FirstOrDefault();
                    if (currentData is null)
                    {
                        await _secRepository.CreateEntityAsync(data);
                        continue;
                    }

                    data.Id = currentData.Id;
                    await _secRepository.UpdateEntityAsync(data);
                }
            }
        }
    }
}
