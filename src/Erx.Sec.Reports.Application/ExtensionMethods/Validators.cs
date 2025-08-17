using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using FluentValidation;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Erx.Sec.Reports.Application.ExtensionMethods
{
    public static class Validators
    {
        public static IRuleBuilderOptions<T, string> DateTimeFormat<T>(this IRuleBuilder<T, string> ruleBuilder, string format, bool isAllowNullOrEmpty = false)
        {
            return ruleBuilder
                .Must(e =>
                {
                    if (isAllowNullOrEmpty && string.IsNullOrWhiteSpace(e)) return true;
                    return DateTime.TryParseExact(e, format, null, DateTimeStyles.AssumeUniversal, out _);
                })
                .WithMessage(e => $"Invalid datetime format, use \"{format}\" format");
        }

        public static IRuleBuilderOptions<T, int> InstrumentExists<T>(this IRuleBuilder<T, int> ruleBuilder, IMySqlRepository mySqlRepository)
        {
            return ruleBuilder
                .MustAsync(async (q, c, t) =>
                {
                    var instruments = await mySqlRepository.GetProductsAsync();
                    return instruments.Any(e => e.Id == c);
                })
                .WithMessage("Instrument not found");
        }

        public static IRuleBuilderOptions<T, int> ProductExists<T>(this IRuleBuilder<T, int> ruleBuilder, IMySqlRepository mySqlRepository)
        {
            return ruleBuilder
                .MustAsync(async (q, c, t) =>
                {
                    var instruments = await mySqlRepository.GetProductsAsync();
                    return instruments.Any(e => e.Id == c);
                })
                .WithMessage("Product not found");
        }

        public static IRuleBuilderOptions<T, string> AccountExists<T>(this IRuleBuilder<T, string> ruleBuilder, IMySqlRepository mySqlRepository)
        {
            return ruleBuilder
                .MustAsync(async (q, c, t) =>
                {
                    var ids = await mySqlRepository.GetAccountIdsDictionaryAsync();
                    return ids.TryGetValue(c, out _);
                })
                .WithMessage("Account not found");
        }

        public static IRuleBuilderOptions<T, string> ThaiIdCardNumber<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e =>
                {
                    var id = e.Replace(" ", string.Empty);
                    return id.Length == 13 && Regex.IsMatch(id, "^[0-9]{13}$");
                })
                .WithMessage("Invalid ID card number format");
        }

        public static IRuleBuilderOptions<T, string> Url<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => Uri.TryCreate(e, UriKind.Absolute, out _))
                .WithMessage("Invalid URL format");
        }

        public static IRuleBuilderOptions<T, string> FileExtension<T>(this IRuleBuilder<T, string> ruleBuilder, params string[] extensions)
        {
            return ruleBuilder
                .Must(e => extensions.Any(e.EndsWith))
                .WithMessage("Invalid file extension");
        }

        public static IRuleBuilderOptions<T, byte[]> FileContent<T>(this IRuleBuilder<T, byte[]> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => e.Length > 0)
                .WithMessage("File content not found");
        }
        public static IRuleBuilderOptions<T, string> EnumType<T>(this IRuleBuilder<T, string> ruleBuilder, Type enumType)
        {
            return ruleBuilder
                .Must(e => Enum.TryParse(enumType, e, true, out _))
                .WithMessage(e => $"Invalid {{PropertyName}}, available values are [{string.Join(",", Enum.GetNames(enumType))}]");
        }

        public static IRuleBuilderOptions<T, string> MustValidInvestorId<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .Must(e => Uuid.TryParse(e, out _))
                .WithMessage(e => "Invalid {{PropertyName}}");
        }

        public static IRuleBuilderOptions<T, string> MustExistInvestor<T>(this IRuleBuilder<T, string> ruleBuilder, IExchangeRepository<Investor> repository)
        {
            return ruleBuilder
                .MustAsync(async (id, token) =>
                {
                    var investor = await repository.GetEntityByIdAsync(id, id);
                    return investor is not null;
                })
                .WithMessage(e => "Investor not found");
        }
    }
}
