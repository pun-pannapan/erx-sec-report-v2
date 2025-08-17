using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Queries.DownloadTaxInvoiceQuery
{
    internal class DownloadTaxInvoiceQueryValidator : AbstractValidator<DownloadTaxInvoiceQuery>
    {
        public DownloadTaxInvoiceQueryValidator()
        {
            RuleFor(e => e.IssueDate)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.DocumentNo)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();
        }
    }
}
