using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.UploadDailyReconciliationReportCommand
{
    internal class UploadDailyReconciliationReportCommandValidator : AbstractValidator<UploadDailyReconciliationReportCommand>
    {
        public UploadDailyReconciliationReportCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
