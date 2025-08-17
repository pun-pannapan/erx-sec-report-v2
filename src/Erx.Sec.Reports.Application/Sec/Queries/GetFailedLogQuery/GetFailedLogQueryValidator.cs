using FluentValidation;
using FluentValidation.Results;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.GetFailedLogQuery
{
    internal class GetFailedLogQueryValidator : AbstractValidator<GetFailedLogQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetFailedLogQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => Guid.TryParse(e, out _))
                .WithMessage("Invalid ID");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
