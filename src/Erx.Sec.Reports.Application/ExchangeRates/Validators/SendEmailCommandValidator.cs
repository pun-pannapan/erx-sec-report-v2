using System;
using Erx.Sec.Reports.Application.ExchangeRates.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ExchangeRates.Validators
{
    public class SendEmailCommandValidator : AbstractValidator<SendEmailCommand>
    {
        public SendEmailCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Must(e => e > DateTime.MinValue)
                .WithMessage("Invalid datetime format, use \"yyyy-MM-dd\" format");
        }
    }
}
