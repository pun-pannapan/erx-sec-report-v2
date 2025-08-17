using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.GenerateWithdrawTaxInvoiceCommand
{
    internal class GenerateWithdrawTaxInvoiceCommandValidator : AbstractValidator<GenerateWithdrawTaxInvoiceCommand>
    {
        public GenerateWithdrawTaxInvoiceCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
