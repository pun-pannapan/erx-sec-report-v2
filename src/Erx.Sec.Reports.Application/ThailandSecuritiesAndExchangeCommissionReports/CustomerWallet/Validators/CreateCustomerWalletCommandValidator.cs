using System.Linq;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Validators
{
    public class CreateCustomerWalletCommandValidator : AbstractValidator<Domain.Models.CustomerWallet>
    {
        public CreateCustomerWalletCommandValidator()
        {
            RuleFor(e => e.ReportDate).NotEmpty();
            RuleFor(e => e.CustomerCode).NotEmpty();
            RuleFor(e => e.WalletType)
                .NotEmpty()
                .MaximumLength(2);
            RuleFor(e => e.WalletFlag)
                .NotEmpty()
                .MaximumLength(2);
            RuleFor(e => e.RegisteredDate).NotEmpty();
            RuleFor(e => e.WalletIssuer)
                .NotEmpty()
                .Must(e =>
                {
                    var enumerable = e as string[] ?? e.ToArray();
                    if (!enumerable.Any()) return false;
                    var issuers = string.Join(",", enumerable);
                    return issuers.Length < 500;
                })
                .WithMessage("Issuers length must not exceed 500 characters");
            RuleFor(e => e.AssetId).NotEmpty();
            RuleFor(e => e.AssetShortName).NotEmpty();
        }
    }
}
