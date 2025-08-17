using System;
using System.Linq;
using Erx.Sec.Reports.Application.ExchangeRates.Queries.FiatExchangeRateQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ExchangeRates.Validators
{
    public class FiatExchangeRateQueryValidator : AbstractValidator<FiatExchangeRateQuery>
    {
        public FiatExchangeRateQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Must(e => e > DateTime.MinValue)
                .WithMessage("Invalid datetime format, use \"yyyy-MM-dd\" format");

            RuleFor(e => e.Currencies)
                .Must(e => e is not null && e.Any())
                .WithMessage("At least 1 currency must be specified");
        }
    }
}
