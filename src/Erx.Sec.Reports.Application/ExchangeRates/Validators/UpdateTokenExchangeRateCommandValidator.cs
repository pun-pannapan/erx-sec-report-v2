using System.Linq;
using Erx.Sec.Reports.Application.ExchangeRates.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ExchangeRates.Validators
{
    public class UpdateTokenExchangeRateCommandValidator : AbstractValidator<UpdateTokenExchangeRateCommand>
    {
        public UpdateTokenExchangeRateCommandValidator()
        {
            RuleFor(e => e.Tokens)
                .Must(e => e is not null && e.Any())
                .WithMessage("At least 1 token must be specified");
        }
    }
}
