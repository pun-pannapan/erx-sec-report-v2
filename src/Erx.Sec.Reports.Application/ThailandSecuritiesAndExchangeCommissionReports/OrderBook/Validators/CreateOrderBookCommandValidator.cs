using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Validators
{
    public class CreateOrderBookCommandValidator : AbstractValidator<CreateOrderBookCommand>
    {
        public CreateOrderBookCommandValidator()
        {
            RuleFor(e => e.OrderState).NotNull();
        }
    }
}
