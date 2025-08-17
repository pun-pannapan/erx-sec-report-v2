using FluentValidation;

namespace Erx.Sec.Reports.Application.Blockchain.Commands.PublishBlockchainCommand
{
    internal class PublishBlockchainCommandValidator : AbstractValidator<PublishBlockchainCommand>
    {
        public PublishBlockchainCommandValidator()
        {
            RuleFor(e => e.Checksum).NotEmpty();
            RuleFor(e => e.Uri).NotEmpty();
            RuleFor(e => e.Label).NotEmpty();
        }
    }
}
