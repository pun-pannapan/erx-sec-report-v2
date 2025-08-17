using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.DecryptFileCommand
{
    public class DecryptFileCommandValidator : AbstractValidator<DecryptFileCommand>
    {
        public DecryptFileCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.FileName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .FileExtension(".csv.gz.enc");

            RuleFor(e => e.Bytes).FileContent();
        }
    }
}
