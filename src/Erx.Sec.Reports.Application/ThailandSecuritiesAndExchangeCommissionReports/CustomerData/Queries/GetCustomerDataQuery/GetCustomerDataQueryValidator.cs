using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.GetCustomerDataQuery
{
    internal class GetCustomerDataQueryValidator : AbstractValidator<GetCustomerDataQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetCustomerDataQuery> context, CancellationToken cancellation = new CancellationToken())
        {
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
