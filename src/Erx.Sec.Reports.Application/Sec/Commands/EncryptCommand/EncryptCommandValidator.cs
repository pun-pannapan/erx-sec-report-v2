using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Commands.EncryptCommand
{
    internal class EncryptCommandValidator : AbstractValidator<EncryptCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<EncryptCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Stream)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => e.Length > 0)
                .WithMessage("File must not be empty");

            RuleFor(e => e.ContentType)
                .Must(e => e == "text/csv")
                .WithMessage("Only text/csv content type");

            RuleFor(e => e.FileName)
                .Must(e => e.EndsWith(".csv"))
                .WithMessage("Only csv file is allowed");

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
