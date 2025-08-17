using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.GenerateTaxInvoiceCommand
{
    internal class GenerateTaxInvoiceCommandValidator : AbstractValidator<GenerateTaxInvoiceCommand>
    {
        public GenerateTaxInvoiceCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
