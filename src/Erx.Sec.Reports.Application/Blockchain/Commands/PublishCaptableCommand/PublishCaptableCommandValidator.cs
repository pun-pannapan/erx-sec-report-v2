using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Blockchain.Commands.PublishCaptableCommand
{
    internal class PublishCaptableCommandValidator : AbstractValidator<PublishCaptableCommand>
    {
        public PublishCaptableCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
