using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryQuery
{
    internal class TradeHistoryQueryValidator : AbstractValidator<TradeHistoryQuery>
    {
        private readonly IMySqlRepository _mySqlRepository;

        public TradeHistoryQueryValidator(IMySqlRepository mySqlRepository)
        {
            _mySqlRepository = mySqlRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<TradeHistoryQuery> context, CancellationToken cancellation = new CancellationToken())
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
                    .MustAsync(async (q, c, t) =>
                    {
                        var instruments = await _mySqlRepository.GetInstrumentsAsync();
                        return instruments.Any(e => e.InstrumentId == c);
                    });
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
                .MustAsync(async (q, c, t) =>
                {
                    var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
                    return ids.TryGetValue(c, out _);
                })
                .WithMessage("Account was not found");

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
