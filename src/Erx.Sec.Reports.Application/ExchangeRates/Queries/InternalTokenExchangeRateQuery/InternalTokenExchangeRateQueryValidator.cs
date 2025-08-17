using FluentValidation;
using FluentValidation.Results;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.InternalTokenExchangeRateQuery
{
    internal class InternalTokenExchangeRateQueryValidator : AbstractValidator<InternalTokenExchangeRateQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<InternalTokenExchangeRateQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Tokens)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => e.Any())
                .WithMessage("{PropertyName} must have at least one value");

            RuleFor(e => e.ThaiDateTime)
                .Must(e => e > DateTime.MinValue)
                .WithMessage("Invalid datetime format, use \"yyyy-MM-dd\" format");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
