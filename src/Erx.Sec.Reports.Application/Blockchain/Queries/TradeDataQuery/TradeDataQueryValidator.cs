using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Blockchain.Queries.TradeDataQuery
{
    internal class TradeDataQueryValidator : AbstractValidator<TradeDataQuery>
    {
        public TradeDataQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
