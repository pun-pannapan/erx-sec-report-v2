using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.MasterFileQuery
{
    internal class MasterFileQueryValidator : AbstractValidator<MasterFileQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<MasterFileQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(MasterFile));

            return base.ValidateAsync(context, cancellation);
        }
    }
}
