using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Queries.DailyCashReconciliationReportQuery
{
    internal class DailyCashReconciliationReportQueryValidator : AbstractValidator<DailyCashReconciliationReportQuery>
    {
        public DailyCashReconciliationReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
