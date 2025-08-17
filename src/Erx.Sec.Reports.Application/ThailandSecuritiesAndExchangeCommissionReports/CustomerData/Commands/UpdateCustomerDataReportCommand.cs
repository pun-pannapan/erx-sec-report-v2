using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands
{
    public class UpdateCustomerDataReportCommand : IRequest<bool>
    {
        public string InvestorId { get; set; }
        public string DateTime { get; set; }
    }

    internal class UpdateCustomerDataReportCommandHandler : IRequestHandler<UpdateCustomerDataReportCommand, bool>
    {
        private readonly IExchangeRepository<Investor> _repository;
        private readonly ISecRepository<Domain.Models.CustomerData> _secRepository;
        private readonly ISecConfiguration _configuration;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger _logger;

        public UpdateCustomerDataReportCommandHandler(
            IExchangeRepository<Investor> repository,
            ISecRepository<Domain.Models.CustomerData> secRepository,
            ISecConfiguration configuration,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider,
            ILogger logger)
        {
            _repository = repository;
            _secRepository = secRepository;
            _configuration = configuration;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateCustomerDataReportCommand request, CancellationToken cancellationToken)
        {
            var investor = await _repository.GetEntityByIdAsync(request.InvestorId, request.InvestorId);
            var excludedList = (await _configuration.GetExcludedInvestorIdsAsync()).ToList();
            if (investor?.AccountOpenedDate is null ||
                investor.AccountClosedDate.HasValue ||
                investor.IsRejectEmailSent ||
                !investor.IsSubmitConfirmed ||
                !investor.IsKycCompleted ||
                excludedList.Any(ex => investor.Id == ex.Value))
                return false;

            var datetime = _dateTimeProvider.TryParse(request.DateTime, out var d)
                ? d
                : _dateTimeProvider.ThaiTime;
            var customerCode = Uuid.Parse(investor.Id).ToGuid().ToString("N");
            var firstDay = new DateTime(datetime.Year, datetime.Month, 1);
            var lastDay = firstDay.AddMonths(1);
            var currentMonthRecord = (await _secRepository.QueryDefinitionAsync(
                    e => e.Where(f => f.ReportDate != null &&
                                      f.ReportDate >= firstDay &&
                                      f.ReportDate < lastDay &&
                                      f.CustomerCode == customerCode),
                    cancellationToken))
                .FirstOrDefault();
            var previousRecord = (await _secRepository.QueryDefinitionAsync(
                    e => e.Where(f => f.CustomerCode == customerCode && f.ReportDate < firstDay),
                    cancellationToken))
                .OrderByDescending(e => e.ReportDate)
                .FirstOrDefault();

            var reportDate = currentMonthRecord?.ReportDate ?? datetime;
            if (investor.AccountOpenedDate >= firstDay.AddHours(-7) && investor.AccountOpenedDate < lastDay.AddHours(-7))
            {
                reportDate = investor.AccountOpenedDate.Value.DateTime.AddHours(7);
            }

            var data = await _mediator.Send(new MapInvestorDataCommand
            {
                ReportDate = reportDate,
                Investor = investor,
                IsUpdate = previousRecord is not null
            }, cancellationToken);

            var isUpdateRequired = data.IsUpdateRequired(currentMonthRecord ?? previousRecord);
            if (!isUpdateRequired)
            {
                _logger.Information("Investor {Id}, update not required", investor.Id);
                return false;
            }
            if (currentMonthRecord is null)
            {
                _logger.Information("Investor {Id}, create record", investor.Id);
                await _secRepository.CreateEntityAsync(data);
                return true;
            }

            data.Id = currentMonthRecord.Id;
            data.LastUpdateDateTime = datetime.AddHours(-7);
            await _secRepository.UpdateEntityAsync(data);
            _logger.Information("Investor {Id}, update record", investor.Id);
            return true;
        }
    }
}
