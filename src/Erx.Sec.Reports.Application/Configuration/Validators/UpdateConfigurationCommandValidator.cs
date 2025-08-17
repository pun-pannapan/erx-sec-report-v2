using Erx.Sec.Reports.Application.Configuration.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Configuration.Validators
{
    public class UpdateConfigurationCommandValidator : AbstractValidator<UpdateConfigurationCommand>
    {
        public UpdateConfigurationCommandValidator()
        {
            RuleFor(e => e.Id).NotEmpty();

            RuleFor(e => e.Value).NotEmpty();

            RuleFor(e => e.Type).NotEmpty();
        }
    }
}
