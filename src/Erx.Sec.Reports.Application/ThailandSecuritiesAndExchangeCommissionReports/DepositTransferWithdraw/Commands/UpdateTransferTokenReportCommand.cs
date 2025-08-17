using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class UpdateTransferTokenReportCommand : IRequest<DtwReport>
    {
        public AccountTransactionMessage AccountTransactionMessage { get; set; }
        public DtwReport DtwReport { get; set; }
        public int ProductId { get; set; }
    }

    internal class UpdateTransferTokenReportCommandHandler : IRequestHandler<UpdateTransferTokenReportCommand, DtwReport>
    {
        private readonly IWalletService _walletService;
        private readonly ISecMapper _secMapper;

        public UpdateTransferTokenReportCommandHandler(IWalletService walletService, ISecMapper secMapper)
        {
            _walletService = walletService;
            _secMapper = secMapper;
        }

        public async Task<DtwReport> Handle(UpdateTransferTokenReportCommand request, CancellationToken cancellationToken)
        {
            var report = request.DtwReport;
            var coldWallet = await _walletService.GetBusinessWalletAsync(request.ProductId);
            var fromInvestor = await _secMapper.GetInvestorByAccountIdAsync(request.AccountTransactionMessage.AccountId);
            var toInvestor = await _secMapper.GetInvestorByAccountIdAsync(request.AccountTransactionMessage.CounterpartyAccountId);
            var fromWallet = await _walletService.GetInvestorWalletAsync(fromInvestor.OktaId, request.ProductId);
            var toWallet = await _walletService.GetInvestorWalletAsync(toInvestor.OktaId, request.ProductId);

            report.CustomerWalletAddress = fromWallet is null ? coldWallet.Address : fromWallet.Address;
            report.DestinationWalletAddress = toWallet is null ? coldWallet.Address : toWallet.Address;

            return report;
        }
    }
}
