using Erx.Sec.Reports.Application.ExtensionMethods;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GeneratedTradeBookReportQuery;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Validators
{
    public class GeneratedTradeBookReportQueryValidator : AbstractValidator<GeneratedTradeBookReportQuery>
    {
        public GeneratedTradeBookReportQueryValidator()
        {
            RuleFor(e => e.DateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");
        }
    }
}
