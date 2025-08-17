using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GenerateCustomerHoldingReportQuery
{
    internal class GenerateCustomerHoldingReportQueryValidator : AbstractValidator<GenerateCustomerHoldingReportQuery>
    {
        public GenerateCustomerHoldingReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
