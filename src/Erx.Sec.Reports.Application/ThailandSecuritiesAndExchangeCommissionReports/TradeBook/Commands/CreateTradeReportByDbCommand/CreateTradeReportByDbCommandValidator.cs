using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands.CreateTradeReportByDbCommand
{
    internal class CreateTradeReportByDbCommandValidator : AbstractValidator<CreateTradeReportByDbCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateTradeReportByDbCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
