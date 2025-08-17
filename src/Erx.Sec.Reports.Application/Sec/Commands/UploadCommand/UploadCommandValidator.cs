using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Commands.UploadCommand
{
    internal class UploadCommandValidator : AbstractValidator<UploadCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Stream)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => e.Length > 0)
                .WithMessage("File must not be empty");

            RuleFor(e => e.ContentType)
                .Must(e => e is "text/csv" or "application/octet-stream")
                .WithMessage("Only text/csv or application/octet-stream content type");

            RuleFor(e => e.FileName)
                .Must(e => e.EndsWith(".csv") || e.EndsWith(".csv.gz.enc"))
                .WithMessage("Only csv file is allowed");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
