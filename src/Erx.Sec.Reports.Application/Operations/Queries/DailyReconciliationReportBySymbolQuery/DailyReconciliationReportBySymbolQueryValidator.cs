using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Queries.DailyReconciliationReportBySymbolQuery
{
    internal class DailyReconciliationReportBySymbolQueryValidator : AbstractValidator<DailyReconciliationReportBySymbolQuery>
    {
        public DailyReconciliationReportBySymbolQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.Symbol)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();
        }
    }
}
