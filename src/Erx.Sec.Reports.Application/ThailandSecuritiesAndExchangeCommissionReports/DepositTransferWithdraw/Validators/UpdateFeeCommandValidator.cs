using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Validators
{
    public class UpdateFeeCommandValidator : AbstractValidator<UpdateFeeCommand>
    {
        public UpdateFeeCommandValidator()
        {
            RuleFor(e => e.AccountTransactionMessage).NotNull();
        }
    }
}
