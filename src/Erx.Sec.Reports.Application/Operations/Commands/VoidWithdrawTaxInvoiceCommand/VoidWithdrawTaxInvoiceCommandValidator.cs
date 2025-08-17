using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.VoidWithdrawTaxInvoiceCommand
{
    internal class VoidWithdrawTaxInvoiceCommandValidator : AbstractValidator<VoidWithdrawTaxInvoiceCommand>
    {
        public VoidWithdrawTaxInvoiceCommandValidator()
        {
            RuleFor(e => e.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            RuleFor(e => e.IssueDate)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.InvestorId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            RuleFor(e => e.VoidedReason)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();
        }
    }
}
