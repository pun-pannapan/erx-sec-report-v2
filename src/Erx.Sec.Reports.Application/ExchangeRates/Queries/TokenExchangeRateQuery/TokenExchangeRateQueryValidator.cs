using FluentValidation;
using System;
using System.Linq;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.TokenExchangeRateQuery
{
    public class TokenExchangeRateQueryValidator : AbstractValidator<TokenExchangeRateQuery>
    {
        public TokenExchangeRateQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Must(e => e > DateTime.MinValue)
                .WithMessage("Invalid datetime format, use \"yyyy-MM-dd\" format");

            RuleFor(e => e.Tokens)
                .Must(e => e is not null && e.Any())
                .WithMessage("At least 1 token must be specified");
        }
    }
}
