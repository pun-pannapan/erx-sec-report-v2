using FluentValidation;

namespace Erx.Sec.Reports.Application.Operations.Commands.SequenceNumberCommand
{
    internal class SequenceNumberCommandValidator : AbstractValidator<SequenceNumberCommand>
    {
        public SequenceNumberCommandValidator()
        {
            RuleFor(e => e.Prefix)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();
        }
    }
}
