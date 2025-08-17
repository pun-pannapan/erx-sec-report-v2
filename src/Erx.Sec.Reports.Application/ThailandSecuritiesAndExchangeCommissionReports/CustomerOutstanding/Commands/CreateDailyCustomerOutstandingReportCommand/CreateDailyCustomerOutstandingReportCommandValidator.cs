using Erx.Sec.Reports.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.CreateDailyCustomerOutstandingReportCommand
{
    internal class CreateDailyCustomerOutstandingReportCommandValidator : AbstractValidator<CreateDailyCustomerOutstandingReportCommand>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateDailyCustomerOutstandingReportCommandValidator(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateDailyCustomerOutstandingReportCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => _dateTimeProvider.TryParse(e, out _));

            return base.ValidateAsync(context, cancellation);
        }
    }
}
