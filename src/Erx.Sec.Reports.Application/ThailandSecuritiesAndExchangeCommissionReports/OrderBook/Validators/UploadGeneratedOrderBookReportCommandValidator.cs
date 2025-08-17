using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Validators
{
    public class UploadGeneratedOrderBookReportCommandValidator : AbstractValidator<UploadGeneratedOrderBookReportCommand>
    {
        public UploadGeneratedOrderBookReportCommandValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
