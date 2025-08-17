using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class UpdateWithdrawTokenReportCommand : IRequest<DtwReport>
    {
        public AccountTransactionMessage AccountTransactionMessage { get; set; }
        public DtwReport DtwReport { get; set; }
        public string OktaId { get; set; }
        public int ProductId { get; set; }
    }

    internal class UpdateWithdrawTokenReportCommandHandler : IRequestHandler<UpdateWithdrawTokenReportCommand, DtwReport>
    {
        private readonly IApexService _apexService;
        private readonly IWalletService _walletService;

        public UpdateWithdrawTokenReportCommandHandler(IApexService apexService, IWalletService walletService)
        {
            _apexService = apexService;
            _walletService = walletService;
        }

        public async Task<DtwReport> Handle(UpdateWithdrawTokenReportCommand request, CancellationToken cancellationToken)
        {
            var message = request.AccountTransactionMessage;
            var report = request.DtwReport;
            var withdraw = await _apexService.GetWithdrawInfoAsync(message.AccountId, message.TransactionReferenceId);
            var externalWalletAddress = "-";
            if (withdraw.WithdrawTransactionDetailsObject is not null &&
                !string.IsNullOrWhiteSpace(withdraw.WithdrawTransactionDetailsObject.ExternalAddress))
            {
                externalWalletAddress = withdraw.WithdrawTransactionDetailsObject.ExternalAddress.Replace("\"", string.Empty).Trim();
            }
            else if (withdraw.TemplateFormObject is not null &&
                     !string.IsNullOrWhiteSpace(withdraw.TemplateFormObject.ExternalAddress))
            {
                externalWalletAddress = withdraw.TemplateFormObject.ExternalAddress.Replace("\"", string.Empty).Trim();
            }

            report.DestinationWalletAddress = externalWalletAddress;
            report.GetWithdrawTicket = withdraw;

            var investorWallet = await _walletService.GetInvestorWalletAsync(request.OktaId, request.ProductId);
            report.CustomerWalletAddress = investorWallet?.Address ?? "-";

            return report;
        }
    }
}
