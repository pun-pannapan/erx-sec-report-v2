using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletFileReportQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Validators
{
    public class BusinessWalletFileReportQueryValidator : AbstractValidator<BusinessWalletFileReportQuery>
    {
        public BusinessWalletFileReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
