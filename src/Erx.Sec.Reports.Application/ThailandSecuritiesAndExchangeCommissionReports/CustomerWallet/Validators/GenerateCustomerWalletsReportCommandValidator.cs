using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Validators
{
    public class GenerateCustomerWalletsReportCommandValidator : AbstractValidator<GenerateCustomerWalletsReportCommand>
    {
        public GenerateCustomerWalletsReportCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
