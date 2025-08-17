using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Queries.DownloadWithdrawTaxInvoiceQuery
{
    internal class DownloadWithdrawTaxInvoiceQueryValidator : AbstractValidator<DownloadWithdrawTaxInvoiceQuery>
    {
        public DownloadWithdrawTaxInvoiceQueryValidator()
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
