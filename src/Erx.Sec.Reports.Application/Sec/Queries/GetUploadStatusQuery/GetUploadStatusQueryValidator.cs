using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.GetUploadStatusQuery
{
    internal class GetUploadStatusQueryValidator : AbstractValidator<GetUploadStatusQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetUploadStatusQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}
