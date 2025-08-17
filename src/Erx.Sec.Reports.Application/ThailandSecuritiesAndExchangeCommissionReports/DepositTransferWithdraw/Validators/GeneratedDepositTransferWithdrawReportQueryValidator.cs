using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.GeneratedDepositTransferWithdrawReportQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Validators
{
    public class GeneratedDepositTransferWithdrawReportQueryValidator : AbstractValidator<GeneratedDepositTransferWithdrawReportQuery>
    {
        public GeneratedDepositTransferWithdrawReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
