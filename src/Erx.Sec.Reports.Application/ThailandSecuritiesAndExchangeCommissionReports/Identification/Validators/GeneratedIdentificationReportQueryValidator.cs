using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.GeneratedIdentificationReportQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Validators
{
    public class GeneratedIdentificationReportQueryValidator : AbstractValidator<GeneratedIdentificationReportQuery>
    {
        public GeneratedIdentificationReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
