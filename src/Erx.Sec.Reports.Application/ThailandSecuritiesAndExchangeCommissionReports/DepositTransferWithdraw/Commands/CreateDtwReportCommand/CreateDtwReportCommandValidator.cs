using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands.CreateDtwReportCommand
{
    internal class CreateDtwReportCommandValidator : AbstractValidator<CreateDtwReportCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateDtwReportCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
