using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Validators
{
    public class CreateDepositTransferWithdrawCommandValidator : AbstractValidator<CreateDepositTransferWithdrawCommand>
    {
        public CreateDepositTransferWithdrawCommandValidator()
        {
            RuleFor(e => e.AccountTransactionMessage).NotNull();
        }
    }
}
