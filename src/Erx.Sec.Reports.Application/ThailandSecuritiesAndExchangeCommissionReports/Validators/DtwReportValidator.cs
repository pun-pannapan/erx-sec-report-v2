using System.Linq;
using Erx.Sec.Reports.Domain.Models;
using FluentValidation;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Validators
{
    public class DtwReportValidator : AbstractValidator<DtwReport>
    {
        public DtwReportValidator()
        {
            // base validations
            RuleFor(e => e.CreateDateTime).NotEmpty();
            RuleFor(e => e.SecReportDate).NotEmpty();
            RuleFor(e => e.LicenseNumber).NotEmpty();
            RuleFor(e => e.DbdNumber).NotEmpty().MaximumLength(13);
            RuleFor(e => e.Id).NotEmpty();

            RuleFor(e => e.ReportDateTime).NotEmpty();
            RuleFor(e => e.CustomerType).NotEmpty();
            RuleFor(e => e.CustomerCode).NotEmpty();
            RuleFor(e => e.CustomerCodeAmlo).MaximumLength(64);
            RuleFor(e => e.CustomerCountry).NotEmpty().MaximumLength(32);
            RuleFor(e => e.CustomerWalletAddress).MaximumLength(64);
            RuleFor(e => e.CustomerWalletIssuers)
                .NotEmpty()
                .Must(e =>
                {
                    var enumerable = e as string[] ?? e.ToArray();
                    if (!enumerable.Any()) return false;
                    var issuers = string.Join(",", enumerable);
                    return issuers.Length < 500;
                })
                .WithMessage("Issuers length must not exceed 500 characters");
            RuleFor(e => e.IsDigitalAsset).NotEmpty();
            RuleFor(e => e.TransactionDateTime).NotEmpty();
            RuleFor(e => e.TransactionNumber)
                .NotEmpty()
                .MaximumLength(64)
                .Matches("^[0-9A-Za-z-_]{1,64}$");
            RuleFor(e => e.AssetIsin).MaximumLength(12);
            RuleFor(e => e.AssetId)
                .NotEmpty()
                .MaximumLength(64);
            RuleFor(e => e.AssetShortName)
                .NotEmpty()
                .MaximumLength(64);
            RuleFor(e => e.TransactionPurpose)
                .NotEmpty()
                .MaximumLength(2);
            RuleFor(e => e.TransactionPurposeDetail).MaximumLength(500);
            RuleFor(e => e.Quantity).NotEmpty();
            RuleFor(e => e.FeeAmount).NotEmpty();
            RuleFor(e => e.FeeCurrency).NotEmpty();
            RuleFor(e => e.FeeThaiBaht).NotEmpty();
            RuleFor(e => e.DestinationIdentityType)
                .NotEmpty()
                .MaximumLength(2);
            RuleFor(e => e.DestinationCountry).MaximumLength(32);
            RuleFor(e => e.DestinationWalletAddress).MaximumLength(64);
            RuleFor(e => e.DestinationBankCode).MaximumLength(32);
            RuleFor(e => e.DestinationBankShortName).MaximumLength(32);
            RuleFor(e => e.DestinationBankAccountNumber).MaximumLength(128);
        }
    }
}
