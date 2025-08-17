using System.Linq;
using Erx.Sec.Reports.Application.ExchangeRates.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ExchangeRates.Validators
{
    public class UpdateFiatExchangeRateCommandValidator : AbstractValidator<UpdateFiatExchangeRateCommand>
    {
        public UpdateFiatExchangeRateCommandValidator()
        {
            RuleFor(e => e.Currencies)
                .Must(e => e is not null && e.Any())
                .WithMessage("At least 1 currency must be specified");
        }
    }
}
