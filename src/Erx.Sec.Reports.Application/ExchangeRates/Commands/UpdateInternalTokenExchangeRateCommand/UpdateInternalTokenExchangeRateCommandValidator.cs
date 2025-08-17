using FluentValidation;
using System.Linq;

namespace Erx.Sec.Reports.Application.ExchangeRates.Commands.UpdateInternalTokenExchangeRateCommand
{
    public class UpdateInternalTokenExchangeRateCommandValidator : AbstractValidator<UpdateInternalTokenExchangeRateCommand>
    {
        public UpdateInternalTokenExchangeRateCommandValidator()
        {
            RuleFor(e => e.Tokens)
                .Must(e => e is not null && e.Any())
                .WithMessage("At least 1 token must be specified");
        }
    }
}
