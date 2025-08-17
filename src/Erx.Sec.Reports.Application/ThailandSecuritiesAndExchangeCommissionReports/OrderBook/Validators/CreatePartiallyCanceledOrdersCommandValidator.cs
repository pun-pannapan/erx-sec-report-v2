using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Validators
{
    public class CreatePartiallyCanceledOrdersCommandValidator : AbstractValidator<CreatePartiallyCanceledOrdersCommand>
    {
        public CreatePartiallyCanceledOrdersCommandValidator()
        {
            RuleFor(e => e.Investor).NotNull();
            RuleFor(e => e.OrderState).NotNull();
        }
    }
}
