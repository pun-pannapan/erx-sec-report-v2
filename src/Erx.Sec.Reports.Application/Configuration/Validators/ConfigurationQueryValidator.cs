using Erx.Sec.Reports.Application.Configuration.Queries.GetConfigurationQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Configuration.Validators
{
    public class ConfigurationQueryValidator : AbstractValidator<ConfigurationQuery>
    {
        public ConfigurationQueryValidator()
        {
            RuleFor(e => e.Type).NotEmpty();
        }
    }
}
