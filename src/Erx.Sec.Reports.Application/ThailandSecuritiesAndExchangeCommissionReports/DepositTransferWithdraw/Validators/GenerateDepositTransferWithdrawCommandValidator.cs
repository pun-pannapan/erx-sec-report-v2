using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Validators
{
    public class GenerateDepositTransferWithdrawCommandValidator : AbstractValidator<GenerateDepositTransferWithdrawCommand>
    {
        public GenerateDepositTransferWithdrawCommandValidator()
        {
            RuleFor(e => e.AccountTransactionMessage).NotNull();
            RuleFor(e => e.ApexProduct).NotNull();
            RuleFor(e => e.CustomerCode).NotEmpty();
            RuleFor(e => e.Investor).NotNull();
            RuleFor(e => e.Investor.InvestorType).NotNull();
            // todo: change to current address
            RuleFor(e => e.Investor.ResidenceCountry)
                .NotEmpty()
                .Must(e => e is not null && !string.IsNullOrWhiteSpace(e.CountryCode));
        }
    }
}
