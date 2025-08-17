using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryQuery
{
    internal class WithdrawHistoryQueryValidator : AbstractValidator<WithdrawHistoryQuery>
    {
        private readonly IMySqlRepository _mySqlRepository;

        public WithdrawHistoryQueryValidator(IMySqlRepository mySqlRepository)
        {
            _mySqlRepository = mySqlRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<WithdrawHistoryQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Page)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .GreaterThan(0);

            RuleFor(e => e.PageSize)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .GreaterThan(0)
                .InclusiveBetween(1, 100);

            When(e => e.ProductId > 0, () =>
            {
                RuleFor(e => e.ProductId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .ProductExists(_mySqlRepository);
            });

            When(e => !string.IsNullOrWhiteSpace(e.Status), () =>
            {
                RuleFor(e => e.Status)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(WithdrawTicketStatus))
                    .Must(e =>
                    {
                        var status = Enum.Parse<WithdrawTicketStatus>(e, true);
                        return status is WithdrawTicketStatus.FullyProcessed
                            or WithdrawTicketStatus.Rejected
                            or WithdrawTicketStatus.UserCanceled;
                    })
                    .WithMessage("Status can only be FullyProcessed or Rejected");
            });

            RuleFor(e => e.OktaId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .AccountExists(_mySqlRepository);

            RuleFor(e => e.FromDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.ToDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            return base.ValidateAsync(context, cancellation);
        }
    }
}
