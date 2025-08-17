using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.EncryptFileCommand
{
    public class EncryptFileCommandValidator : AbstractValidator<EncryptFileCommand>
    {
        public EncryptFileCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.FileName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .FileExtension(".csv");

            RuleFor(e => e.Bytes).FileContent();
        }
    }
}
