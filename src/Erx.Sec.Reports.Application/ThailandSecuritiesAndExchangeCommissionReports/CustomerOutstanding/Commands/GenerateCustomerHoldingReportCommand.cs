using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GenerateCustomerHoldingReportQuery;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands
{
    public class GenerateCustomerHoldingReportCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class GenerateCustomerHoldingReportCommandHandler : IRequestHandler<GenerateCustomerHoldingReportCommand, bool>
    {
        private readonly IExchangeRepository<OutstandingAssets> _outstandingAssetsRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;

        public GenerateCustomerHoldingReportCommandHandler(
            IExchangeRepository<OutstandingAssets> outstandingAssetsRepository,
            IDateTimeProvider dateTimeProvider,
            IMediator mediator)
        {
            _outstandingAssetsRepository = outstandingAssetsRepository;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
        }

        public async Task<bool> Handle(GenerateCustomerHoldingReportCommand request, CancellationToken cancellationToken)
        {
            var d = _dateTimeProvider.Parse(request.DateTime);
            var datetime = new DateTime(d.Year, d.Month, 1).AddMonths(1).AddDays(-1);
            var assets = await _mediator.Send(new GenerateCustomerHoldingReportQuery
            {
                DateTime = request.DateTime
            }, cancellationToken);
            var queryDateTime = datetime.ToString("yyyy-MM-dd");
            var existingAssets = (await _outstandingAssetsRepository
                    .QueryDefinitionAsync(
                        q => q.Where(e => e.DateTime == queryDateTime),
                        cancellationToken))
                .ToList();
            foreach (var asset in assets.Select(e => new OutstandingAssets
            {
                DateTime = e.DateTime,
                Assets = e.Assets,
                Id = e.Id
            }))
            {
                await (existingAssets.Any(e => e.Id == asset.Id)
                    ? _outstandingAssetsRepository.UpdateEntityAsync(asset)
                    : _outstandingAssetsRepository.CreateEntityAsync(asset));
            }

            return true;
        }
    }
}
