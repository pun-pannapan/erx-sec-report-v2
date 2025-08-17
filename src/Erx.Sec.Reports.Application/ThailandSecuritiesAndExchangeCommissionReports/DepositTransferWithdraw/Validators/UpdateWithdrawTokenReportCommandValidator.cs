using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Validators
{
    public class UpdateWithdrawTokenReportCommandValidator : AbstractValidator<UpdateWithdrawTokenReportCommand>
    {
        public UpdateWithdrawTokenReportCommandValidator()
        {
            RuleFor(e => e.AccountTransactionMessage).NotNull();
            RuleFor(e => e.DtwReport).NotNull();
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.ProductId).NotEmpty();
        }
    }
}
