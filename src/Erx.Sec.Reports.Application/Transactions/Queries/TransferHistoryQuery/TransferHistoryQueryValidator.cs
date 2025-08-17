using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TransferHistoryQuery
{
    internal class TransferHistoryQueryValidator : AbstractValidator<TransferHistoryQuery>
    {
        private readonly IMySqlRepository _mySqlRepository;

        public TransferHistoryQueryValidator(IMySqlRepository mySqlRepository)
        {
            _mySqlRepository = mySqlRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<TransferHistoryQuery> context, CancellationToken cancellation = new CancellationToken())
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

            When(e => !string.IsNullOrWhiteSpace(e.State), () =>
            {
                RuleFor(e => e.State)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(TransferState))
                    .Must(e =>
                    {
                        var status = Enum.Parse<TransferState>(e, true);
                        return status is TransferState.Accepted or TransferState.Rejected;
                    })
                    .WithMessage("State can only be Accepted or Rejected");
            });

            When(e => !string.IsNullOrWhiteSpace(e.Type), () =>
            {
                RuleFor(e => e.Type)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(TransferType));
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
