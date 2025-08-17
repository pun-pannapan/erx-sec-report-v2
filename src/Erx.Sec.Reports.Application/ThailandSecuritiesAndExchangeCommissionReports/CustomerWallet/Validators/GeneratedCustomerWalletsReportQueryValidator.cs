using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.GeneratedCustomerWalletsReportQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Validators
{
    public class GeneratedCustomerWalletsReportQueryValidator : AbstractValidator<GeneratedCustomerWalletsReportQuery>
    {
        public GeneratedCustomerWalletsReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
