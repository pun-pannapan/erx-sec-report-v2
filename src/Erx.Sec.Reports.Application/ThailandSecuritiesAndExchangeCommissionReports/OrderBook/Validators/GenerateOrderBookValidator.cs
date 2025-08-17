using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Validators
{
    public class GenerateOrderBookValidator : AbstractValidator<GenerateOrderBookCommand>
    {
        public GenerateOrderBookValidator()
        {
            RuleFor(e => e.Investor).NotNull();
            RuleFor(e => e.OrderState).NotNull();
        }
    }
}
