using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand
{
    public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
    {
        public UploadFileCommandValidator()
        {
            RuleFor(e => e.FileName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .FileExtension(".csv.gz.enc", ".csv");

            RuleFor(e => e.Bytes).FileContent();
        }
    }
}
