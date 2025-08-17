using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Validators
{
    public class OrderBookValidator : AbstractValidator<Domain.Models.OrderBook>
    {
        public OrderBookValidator()
        {
            // base validations
            RuleFor(e => e.CreateDateTime).NotEmpty();
            RuleFor(e => e.SecReportDate).NotEmpty();
            RuleFor(e => e.LicenseNumber).NotEmpty();
            RuleFor(e => e.DbdNumber).NotEmpty().MaximumLength(13);
            RuleFor(e => e.Id).NotEmpty();

            RuleFor(e => e.AssetIsin).MaximumLength(12);
            RuleFor(e => e.AssetId)
                .NotEmpty()
                .MaximumLength(64);
            RuleFor(e => e.OrderDateTime).NotEmpty();
            RuleFor(e => e.OrderNo)
                .NotEmpty()
                .MaximumLength(64)
                .Matches("^[0-9A-Za-z-_]{1,64}$");
            RuleFor(e => e.IsRouting).NotEmpty();
            RuleFor(e => e.RoutingDetail).MaximumLength(64);
            RuleFor(e => e.CustomerType)
                .NotEmpty()
                .MaximumLength(2);
            RuleFor(e => e.CustomerCode)
                .NotEmpty()
                .MaximumLength(64)
                .Matches("^[0-9A-Za-z]{1,64}$");
            RuleFor(e => e.CustomerCodeAmlo).MaximumLength(64);
            RuleFor(e => e.UserRole)
                .NotEmpty()
                .MaximumLength(2);
            RuleFor(e => e.IsAlgorithmic).NotEmpty();
            RuleFor(e => e.IsShortSell).NotEmpty();
            RuleFor(e => e.IsBuy).NotEmpty();
            RuleFor(e => e.OrderStatus)
                .NotEmpty()
                .MaximumLength(2);
            RuleFor(e => e.OrderTypeCode)
                .NotEmpty()
                .MaximumLength(3);
            RuleFor(e => e.SubTypeCode)
                .NotEmpty()
                .MaximumLength(1);
            RuleFor(e => e.CurrencyId)
                .NotEmpty()
                .MaximumLength(64);
            RuleFor(e => e.OrderCurrencyShortName)
                .NotEmpty()
                .MaximumLength(64);
            //RuleFor(e => e.IsTriggerPrice).NotEmpty();
            RuleFor(e => e.Quantity).NotEmpty();
            //RuleFor(e => e.IsFillOrKill).NotEmpty();
            RuleFor(e => e.ActiveFromCode)
                .NotEmpty()
                .MaximumLength(1);
            RuleFor(e => e.ActiveUntilCode)
                .NotEmpty()
                .MaximumLength(1);
            RuleFor(e => e.CustomerIpAddress)
                .NotEmpty()
                .MaximumLength(64);
        }
    }
}
