using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.ReIssueTaxInvoiceCommand
{
    internal class ReIssueTaxInvoiceCommandValidator : AbstractValidator<ReIssueTaxInvoiceCommand>
    {
        public ReIssueTaxInvoiceCommandValidator()
        {
            RuleFor(e => e.InvestorId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
