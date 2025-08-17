using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models;
using ERX;
using MediatR;
using Serilog;
using Serilog.Context;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class CreateDepositTransferWithdrawCommand : IRequest
    {
        public AccountTransactionMessage AccountTransactionMessage { get; set; }
    }

    internal class CreateDepositTransferWithdrawHandler : AsyncRequestHandler<CreateDepositTransferWithdrawCommand>
    {
        private readonly ISecRepository<DtwReport> _secRepository;
        private readonly ISecMapper _secMapper;
        private readonly IApexService _apexService;
        private readonly ILogger _logger;
        private readonly IMediator _mediator;
        private readonly ISecConfiguration _configuration;

        public CreateDepositTransferWithdrawHandler(
            ISecRepository<DtwReport> secRepository,
            ISecMapper secMapper,
            IApexService apexService,
            ILogger logger,
            IMediator mediator,
            ISecConfiguration configuration)
        {
            _secRepository = secRepository;
            _secMapper = secMapper;
            _apexService = apexService;
            _logger = logger;
            _mediator = mediator;
            _configuration = configuration;
        }

        protected override async Task Handle(CreateDepositTransferWithdrawCommand request, CancellationToken cancellationToken)
        {
            var excludedList = await _configuration.GetExcludedAccountIdsAsync();
            if (excludedList.Any(e => e.Value == request.AccountTransactionMessage.AccountId.ToString()))
            {
                _logger.Information("Account: {AccountId} is in excluded list",
                    request.AccountTransactionMessage.AccountId);
                return;
            }

            if (request.AccountTransactionMessage.TransactionType == TransactionType.Fee)
            {
                await _mediator.Send(new UpdateFeeCommand
                {
                    AccountTransactionMessage = request.AccountTransactionMessage
                }, cancellationToken);
                return;
            }

            var query = await _secRepository.QueryDefinitionAsync(
                f => f.Where(e => e.AccountTransactionMessage.TransactionId == request.AccountTransactionMessage.TransactionId),
                cancellationToken);
            if (query.Any())
            {
                _logger.Information("Transaction already exists");
                return;
            }

            var data = await MapAsync(request.AccountTransactionMessage);
            if (data is null) return;
            await _secRepository.CreateEntityAsync(data);
        }

        private async Task<DtwReport> MapAsync(AccountTransactionMessage message)
        {
            var investor = await _secMapper.GetInvestorByAccountIdAsync(message.AccountId);
            if (investor is null) return null;

            string customerCode;
            if (Uuid.TryParse(investor.Id, out var id))
            {
                customerCode = id.ToGuid().ToString("N");
            }
            else
            {
                customerCode = investor.Id;
                _logger.Warning("Cannot parse {InvestorId}", investor.Id);
            }
            LogContext.PushProperty("CustomerCode", customerCode);

            var product = await _apexService.GetProductByIdAsync(message.ProductId);
            var report = await _mediator.Send(new GenerateDepositTransferWithdrawCommand
            {
                AccountTransactionMessage = message,
                ApexProduct = product,
                CustomerCode = customerCode,
                Investor = investor
            });

            if (product.ProductType == ProductType.NationalCurrency)
            {
                var bank = investor.BankAccounts?.FirstOrDefault(e => e.IsPrimary);
                var bankCode = bank?.BankCode;
                var bankShortName = bank is null ? null : await _secMapper.GetBankShortNameAsync(bank.BankCode);
                if (bank is null)
                {
                    _logger.Warning("Investor {InvestorId} bank not found", investor.Id);
                }
                report.DestinationBankAccountNumber = bank?.AccountNumber.Trim() ?? "-";
                report.DestinationBankCode = bankCode?.Trim() ?? "-";
                report.DestinationBankShortName = bankShortName?.Trim() ?? "-";
                report.DestinationCountry = bank is null ? "-" : await _secMapper.GetCountryCodeAsync(bank.Country) ?? "-";
                return report;
            }

            switch (message.TransactionReferenceType)
            {
                case TransactionReferenceType.Deposit:
                    report = await _mediator.Send(new UpdateDepositTokenReportCommand
                    {
                        AccountTransactionMessage = message,
                        DtwReport = report,
                        Product = product,
                        OktaId = investor.OktaId
                    });
                    break;
                case TransactionReferenceType.Withdraw:
                    report = await _mediator.Send(new UpdateWithdrawTokenReportCommand
                    {
                        AccountTransactionMessage = message,
                        OktaId = investor.OktaId,
                        DtwReport = report,
                        ProductId = product.ProductId
                    });
                    break;
                case TransactionReferenceType.Transfer:
                    report = await _mediator.Send(new UpdateTransferTokenReportCommand
                    {
                        AccountTransactionMessage = message,
                        DtwReport = report,
                        ProductId = product.ProductId
                    });
                    break;
            }

            return report;
        }
    }
}
