using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingJsonReportQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Validators
{
    public class CustomerOutstandingJsonReportQueryValidator : AbstractValidator<CustomerOutstandingJsonReportQuery>
    {
        public CustomerOutstandingJsonReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
