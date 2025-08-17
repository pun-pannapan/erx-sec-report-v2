using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using Serilog;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class UpdateDepositTokenReportCommand : IRequest<DtwReport>
    {
        public AccountTransactionMessage AccountTransactionMessage { get; set; }
        public DtwReport DtwReport { get; set; }
        public string OktaId { get; set; }
        public ApexProduct Product { get; set; }
    }

    internal class UpdateDepositTokenReportCommandHandler : IRequestHandler<UpdateDepositTokenReportCommand, DtwReport>
    {
        private readonly ILogger _logger;
        private readonly IApexService _apexService;
        private readonly IWalletService _walletService;

        public UpdateDepositTokenReportCommandHandler(IWalletService walletService, IApexService apexService, ILogger logger)
        {
            _walletService = walletService;
            _apexService = apexService;
            _logger = logger;
        }

        public async Task<DtwReport> Handle(UpdateDepositTokenReportCommand request, CancellationToken cancellationToken)
        {
            var message = request.AccountTransactionMessage;
            var report = request.DtwReport;
            var deposit = await _apexService.GetDepositInfoAsync(message.AccountId, message.TransactionReferenceId);
            if (deposit is null)
            {
                _logger.Warning("{Type} information not found, ticket ID: {ReferenceId}", message.TransactionReferenceType, message.TransactionReferenceId);
            }
            report.DestinationWalletAddress = deposit is null || string.IsNullOrWhiteSpace(deposit.FromAddress) ? "-" : deposit.FromAddress;
            report.CustomerWalletAddress = deposit is null || string.IsNullOrWhiteSpace(deposit.ToAddress) ? "-" : deposit.ToAddress;
            report.DepositInfo = deposit;

            if (deposit is not null && !string.IsNullOrWhiteSpace(deposit.FromAddress))
            {
                await CreateWalletAsync(request.Product, deposit.FromAddress, request.OktaId, message.AccountId);
            }

            if (deposit is not null && !string.IsNullOrWhiteSpace(deposit.ToAddress))
            {
                await CreateWalletAsync(request.Product, deposit.ToAddress, request.OktaId, message.AccountId);
            }

            return report;
        }

        private async Task CreateWalletAsync(ApexProduct product, string walletAddress, string oktaId, int accountId)
        {
            if (string.IsNullOrWhiteSpace(walletAddress) ||
                await _walletService.WalletExistsAsync(product.ProductId, walletAddress)) return;

            await _walletService.CreateWalletAsync(new CreateWalletRequest
            {
                ProductId = product.ProductId,
                Username = oktaId,
                AccountId = accountId,
                TokenType = product.Product,
                WalletAddress = walletAddress,
                WalletType = WalletType.Hot
            });
        }
    }
}
