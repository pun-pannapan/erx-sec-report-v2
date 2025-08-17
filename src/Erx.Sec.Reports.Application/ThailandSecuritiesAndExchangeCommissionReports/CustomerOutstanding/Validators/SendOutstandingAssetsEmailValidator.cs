using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Validators
{
    internal class SendOutstandingAssetsEmailValidator : AbstractValidator<SendOutstandingAssetsEmail>
    {
        public SendOutstandingAssetsEmailValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
