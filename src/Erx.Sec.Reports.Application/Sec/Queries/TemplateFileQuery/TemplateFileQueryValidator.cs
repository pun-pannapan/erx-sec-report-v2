using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.TemplateFileQuery
{
    internal class TemplateFileQueryValidator : AbstractValidator<TemplateFileQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<TemplateFileQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(TemplateFile));

            return base.ValidateAsync(context, cancellation);
        }
    }
}
