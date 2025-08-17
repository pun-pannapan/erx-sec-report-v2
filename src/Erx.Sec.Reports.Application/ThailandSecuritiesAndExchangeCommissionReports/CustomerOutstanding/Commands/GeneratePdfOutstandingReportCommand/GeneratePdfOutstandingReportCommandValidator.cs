using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.GeneratePdfOutstandingReportCommand
{
    internal class GeneratePdfOutstandingReportCommandValidator : AbstractValidator<GeneratePdfOutstandingReportCommand>
    {
        private readonly IExchangeRepository<Investor> _exchangeRepository;

        public GeneratePdfOutstandingReportCommandValidator(IExchangeRepository<Investor> exchangeRepository)
        {
            _exchangeRepository = exchangeRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GeneratePdfOutstandingReportCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.InvestorId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidInvestorId()
                .MustExistInvestor(_exchangeRepository);

            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
            return base.ValidateAsync(context, cancellation);
        }
    }
}
