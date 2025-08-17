using Erx.Sec.Reports.Application.ExtensionMethods;
using FluentValidation;

namespace Erx.Sec.Reports.Application.Blockchain.Commands.PublishTradeDataCommand
{
    internal class PublishTradeDataCommandValidator : AbstractValidator<PublishTradeDataCommand>
    {
        public PublishTradeDataCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
