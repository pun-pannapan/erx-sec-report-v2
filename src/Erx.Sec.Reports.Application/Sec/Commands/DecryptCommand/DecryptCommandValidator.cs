using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Commands.DecryptCommand
{
    internal class DecryptCommandValidator : AbstractValidator<DecryptCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<DecryptCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Stream)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => e.Length > 0)
                .WithMessage("File must not be empty");

            RuleFor(e => e.ContentType)
                .Must(e => e == "application/octet-stream")
                .WithMessage("Only application/octet-stream content type");

            RuleFor(e => e.FileName)
                .Must(e => e.EndsWith(".gz.enc"))
                .WithMessage("Only .gz.enc file is allowed");

            When(e => e.IsMonthly, () =>
            {
                RuleFor(e => e.DateTime)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .DateTimeFormat("yyyy-MM");
            });

            When(e => !e.IsMonthly, () =>
            {
                RuleFor(e => e.DateTime)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .DateTimeFormat("yyyy-MM-dd");
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}
