using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands.CreateDepositRecordsCommand
{
    internal class CreateDepositRecordsCommandValidator : AbstractValidator<CreateDepositRecordsCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateDepositRecordsCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
            return base.ValidateAsync(context, cancellation);
        }
    }
}
