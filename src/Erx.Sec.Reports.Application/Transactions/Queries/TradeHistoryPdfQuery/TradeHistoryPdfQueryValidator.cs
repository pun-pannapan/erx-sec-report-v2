using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryPdfQuery
{
    internal class TradeHistoryPdfQueryValidator : AbstractValidator<TradeHistoryPdfQuery>
    {
        private readonly IMySqlRepository _mySqlRepository;

        public TradeHistoryPdfQueryValidator(IMySqlRepository mySqlRepository)
        {
            _mySqlRepository = mySqlRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<TradeHistoryPdfQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            When(e => !string.IsNullOrEmpty(e.Side), () =>
            {
                RuleFor(e => e.Side)
                    .Cascade(CascadeMode.Stop)
                    .EnumType(typeof(Side));
            });

            When(e => e.InstrumentId > 0, () =>
            {
                RuleFor(e => e.InstrumentId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .InstrumentExists(_mySqlRepository);
            });

            When(e => !string.IsNullOrWhiteSpace(e.Side), () =>
            {
                RuleFor(e => e.Side)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .EnumType(typeof(Side));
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
