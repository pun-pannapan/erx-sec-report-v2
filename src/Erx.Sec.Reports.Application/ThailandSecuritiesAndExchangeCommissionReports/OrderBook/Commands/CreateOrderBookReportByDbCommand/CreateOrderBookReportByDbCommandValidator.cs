using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands.CreateOrderBookReportByDbCommand
{
    internal class CreateOrderBookReportByDbCommandValidator : AbstractValidator<CreateOrderBookReportByDbCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateOrderBookReportByDbCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
