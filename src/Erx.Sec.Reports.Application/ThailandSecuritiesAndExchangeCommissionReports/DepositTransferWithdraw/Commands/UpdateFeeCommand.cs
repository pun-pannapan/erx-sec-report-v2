using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Exceptions;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using Serilog;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class UpdateFeeCommand : IRequest
    {
        public AccountTransactionMessage AccountTransactionMessage { get; set; }
    }

    internal class UpdateFeeCommandHandler : AsyncRequestHandler<UpdateFeeCommand>
    {
        private readonly ISecMapper _secMapper;
        private readonly ISecRepository<DtwReport> _secRepository;
        private readonly IApexService _apexService;
        private readonly ILogger _logger;

        public UpdateFeeCommandHandler(
            ISecMapper secMapper,
            ISecRepository<DtwReport> secRepository,
            IApexService apexService,
            ILogger logger)
        {
            _secMapper = secMapper;
            _secRepository = secRepository;
            _apexService = apexService;
            _logger = logger;
        }

        protected override async Task Handle(UpdateFeeCommand request, CancellationToken cancellationToken)
        {
            await Task.Delay(5000, cancellationToken);
            var message = request.AccountTransactionMessage;
            var investor = await _secMapper.GetInvestorByAccountIdAsync(message.AccountId);
            if (investor is null) return;

            var dataQuery = await _secRepository.QueryDefinitionAsync(e => e.Where(f =>
                f.AccountTransactionMessage != null &&
                f.AccountTransactionMessage.AccountId == message.AccountId &&
                f.AccountTransactionMessage.TransactionReferenceId == message.TransactionReferenceId),
                cancellationToken);
            var data = dataQuery.FirstOrDefault();
            if (data is null)
            {
                throw new TransactionNotFoundException($"Update fee for transaction {message.TransactionId} was not found");
            }
            var product = await _apexService.GetProductByIdAsync(message.ProductId);
            data.FeeAmount = message.CR > 0 ? message.CR : message.DR;
            data.Quantity += data.FeeAmount ?? 0;
            data.FeeCurrency = product.Product;
            if (product.ProductType == ProductType.NationalCurrency)
            {
                data.FeeThaiBaht = message.CR > 0 ? message.CR : message.DR;
            }
            await _secRepository.UpdateEntityAsync(data);
        }
    }
}
