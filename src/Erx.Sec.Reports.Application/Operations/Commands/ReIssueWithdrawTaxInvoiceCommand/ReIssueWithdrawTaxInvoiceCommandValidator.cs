using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.ReIssueWithdrawTaxInvoiceCommand
{
    internal class ReIssueWithdrawTaxInvoiceCommandValidator : AbstractValidator<ReIssueWithdrawTaxInvoiceCommand>
    {
        private readonly IExchangeRepository<Investor> _repository;

        public ReIssueWithdrawTaxInvoiceCommandValidator(
            IExchangeRepository<Investor> repository)
        {
            _repository = repository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<ReIssueWithdrawTaxInvoiceCommand> context, CancellationToken cancellation = default)
        {
            RuleFor(e => e.InvestorId)
               .Cascade(CascadeMode.Stop)
               .NotEmpty()
               .MustAsync(async (investorId, cancellation) =>
               {
                   var investor = await GetInvestor(investorId);
                   if (investor is null)
                       return false;

                   context.InstanceToValidate.Investor = investor;
                   return true;
               })
               .WithMessage("Investor is not found.");

            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .DateTimeFormat("yyyy-MM-dd");

            return base.ValidateAsync(context, cancellation);
        }

        private async Task<Investor> GetInvestor(string investorId)
        {
            var investor = await _repository.GetEntityByIdAsync(investorId);
            return investor;
        }
    }
}
