using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Blockchain.Queries.CaptableQuery
{
    internal class CaptableQueryValidator : AbstractValidator<CaptableQuery>
    {
        public CaptableQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
