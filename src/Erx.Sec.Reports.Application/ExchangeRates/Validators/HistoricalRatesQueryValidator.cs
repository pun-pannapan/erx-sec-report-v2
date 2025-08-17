using Erx.Sec.Reports.Application.ExchangeRates.Queries.HistoricalRatesQuery;
using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ExchangeRates.Validators
{
    public class HistoricalRatesQueryValidator : AbstractValidator<HistoricalRatesQuery>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public HistoricalRatesQueryValidator(
            IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<HistoricalRatesQuery> context, CancellationToken cancellation = default)
        {
            RuleFor(e => e.Token)
                .NotEmpty()
                .WithMessage("Token name is required.");

            RuleFor(e => e.From)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("From is required.")
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.To)
               .Cascade(CascadeMode.Stop)
               .NotEmpty()
               .WithMessage("To is required.")
               .DateTimeFormat("yyyy-MM-dd")
               .GreaterThanOrEqualTo(e => e.From)
               .WithMessage("To date must be greater than From date.");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
