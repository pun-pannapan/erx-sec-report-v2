using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.GeneratedBusinessWalletsReportQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Validators
{
    public class GeneratedBusinessWalletsReportQueryValidator : AbstractValidator<GeneratedBusinessWalletsReportQuery>
    {
        public GeneratedBusinessWalletsReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
