using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.GetCustomerDataQuery
{
    public class GetCustomerDataQuery : IRequest<GetCustomerDataQueryResult>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }

    internal class GetCustomerDataQueryHandler : IRequestHandler<GetCustomerDataQuery, GetCustomerDataQueryResult>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _repository;
        private readonly IMediator _mediator;
        private readonly ISecMapper _secMapper;
        private readonly ISecRepository<Domain.Models.CustomerData> _secRepository;

        public GetCustomerDataQueryHandler(
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> repository,
            IMediator mediator,
            ISecMapper secMapper, ISecRepository<Domain.Models.CustomerData> secRepository)
        {
            _dateTimeProvider = dateTimeProvider;
            _repository = repository;
            _mediator = mediator;
            _secMapper = secMapper;
            _secRepository = secRepository;
        }

        public async Task<GetCustomerDataQueryResult> Handle(GetCustomerDataQuery request, CancellationToken cancellationToken)
        {
            //await _mediator.Send(new GenerateCustomerDataReportCommand
            //{
            //    DateTime = request.FromDateTime,
            //    IsOverwrite = true
            //}, cancellationToken);


            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).ToUniversalTime();
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).ToUniversalTime();
            var investors = (await _repository.QueryDefinitionAsync(e => e.Where(f => f.BankAccounts != null), cancellationToken))
                .Where(e => e.BankAccounts.Any(f => f.CreatedDate >= fromDateTime && f.CreatedDate < toDateTime))
                .OrderBy(e => e.AccountOpenedDate)
                .ToList();
            var secReportDate = _dateTimeProvider.Parse(request.ToDateTime).AddDays(-1).ToString("yyyyMMdd");
            //var totalCurrent = await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.SecReportDate == secReportDate),
            //    cancellationToken);
            //var count = totalCurrent.Count();

            foreach (var investor in investors)
            {
                if (!investor.AccountOpenedDate.HasValue ||
                    investor.AccountClosedDate.HasValue ||
                    investor.IsRejectEmailSent) continue;

                var bank = investor.BankAccounts
                    .Where(e => e.CreatedDate >= fromDateTime && e.CreatedDate < toDateTime)
                    .OrderByDescending(e => e.CreatedDate)
                    .FirstOrDefault();

                if (bank is null) continue;

                var data = await _mediator.Send(new MapInvestorDataCommand
                {
                    ReportDate = bank.CreatedDate.UtcDateTime.AddHours(7),
                    IsUpdate = false,
                    Investor = investor
                }, cancellationToken);

                var bankBranchShortName = await _secMapper.GetBankShortNameAsync(bank.BankCode);
                data.BankAccountNumber = bank.AccountNumber;
                data.BankBranchCode = bank.BankBranchCode;
                data.BankShortName = bankBranchShortName;

                var previousQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(
                        f => f.SecReportDate == data.SecReportDate && f.CustomerCode == data.CustomerCode),
                    cancellationToken);
                var isUpdate = previousQuery.FirstOrDefault() is not null;

                var currentDataQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(
                        f => f.SecReportDate == secReportDate && f.CustomerCode == data.CustomerCode),
                    cancellationToken);
                var currentMonthRecord = currentDataQuery.FirstOrDefault();
                data.IsUpdate = isUpdate;
                data.SecReportDate = secReportDate;
                if (currentMonthRecord is null)
                {
                    await _secRepository.CreateEntityAsync(data);
                    continue;
                }

                data.Id = currentMonthRecord.Id;
                await _secRepository.UpdateEntityAsync(data);
            }

            await _mediator.Send(new GenerateCustomerDataReportCommand
            {
                DateTime = request.FromDateTime,
                IsOverwrite = true
            }, cancellationToken);
            return default;
        }
    }
}
