using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Queries.TaxInvoiceQuery
{
    internal class TaxInvoiceQueryValidator : AbstractValidator<TaxInvoiceQuery>
    {
        public TaxInvoiceQueryValidator(IDateTimeProvider dateTimeProvider)
        {
            RuleFor(e => e.FromDate)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.ToDate)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd", true)
                .Must((t, e) =>
                {
                    if (string.IsNullOrWhiteSpace(e)) return true;
                    var fromDate = dateTimeProvider.Parse(t.FromDate);
                    var toDate = dateTimeProvider.Parse(e);
                    return toDate > fromDate;
                })
                .WithMessage("FromDate must be prior to ToDate")
                .Must((t, e) =>
                {
                    var fromDate = dateTimeProvider.Parse(t.FromDate);
                    var toDate = dateTimeProvider.Parse(e);

                    var dateDiff = toDate - fromDate;
                    return dateDiff.Days <= 31;
                })
                .WithMessage("Maximum date rage is 31 days");
        }
    }
}
