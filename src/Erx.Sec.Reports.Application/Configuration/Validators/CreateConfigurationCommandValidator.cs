using Erx.Sec.Reports.Application.Configuration.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Configuration.Validators
{
    public class CreateConfigurationCommandValidator : AbstractValidator<CreateConfigurationCommand>
    {
        public CreateConfigurationCommandValidator()
        {
            RuleFor(e => e.Value).NotEmpty();

            RuleFor(e => e.Type).NotEmpty();
        }
    }
}
