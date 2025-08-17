using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.GeneratePdfOutstandingReportCommand
{
    public class GeneratePdfOutstandingReportCommand : IRequest<GeneratePdfOutstandingReportCommandResult>
    {
        public string InvestorId { get; set; }
        public string DateTime { get; set; }
    }

    internal class GeneratePdfOutstandingReportCommandHandler : IRequestHandler<GeneratePdfOutstandingReportCommand, GeneratePdfOutstandingReportCommandResult>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<OutstandingAssets> _outstandingAssetRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IPdfConverter _pdfService;
        private readonly IConfiguration _configuration;

        public GeneratePdfOutstandingReportCommandHandler(IExchangeRepository<Investor> investorRepository, IExchangeRepository<OutstandingAssets> outstandingAssetRepository, IDateTimeProvider dateTimeProvider, IPdfConverter pdfService, IConfiguration configuration)
        {
            _investorRepository = investorRepository;
            _outstandingAssetRepository = outstandingAssetRepository;
            _dateTimeProvider = dateTimeProvider;
            _pdfService = pdfService;
            _configuration = configuration;
        }

        public async Task<GeneratePdfOutstandingReportCommandResult> Handle(GeneratePdfOutstandingReportCommand request, CancellationToken cancellationToken)
        {
            var d = _dateTimeProvider.Parse(request.DateTime);
            var datetime = new DateTime(d.Year, d.Month, 1).AddMonths(1).AddDays(-1);
            var datetimeString = datetime.ToString("yyyy-MM-dd");
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId, request.InvestorId);
            var investorAssetsList = (await _outstandingAssetRepository.QueryDefinitionAsync(e => e.Where(f => f.DateTime == datetimeString && f.Id == investor.OktaId), cancellationToken)).ToList();

            if (investor.AccountClosedDate is not null)
            {
                throw new Exception("Account closed");
            }

            if (!TryGetAssets(investorAssetsList, investor.OktaId, out var assets))
            {
                throw new Exception("Asset not found");
            }

            if (!TryGetInvestorPassword(investor, out var password))
            {
                throw new Exception("Phone number not set");
            }

            if (!TryGetEmailAddress(investor, out var email))
            {
                throw new Exception("Email not set");
            }

            var obj = new
            {
                date = datetime,
                email = email,
                fullName = investor.IsCorporate ? investor.CorporateNameEn : investor.FullName,
                accountNo = investor.Id,
                records = assets.Assets.Select(e => new
                {
                    asset = e.Symbol,
                    amount = Math.Round(e.Balance, e.DecimalPlaces, MidpointRounding.ToZero).ToString($"N{e.DecimalPlaces}"),
                    baht = (e.Balance * e.ExchangeRate).ToString("N")
                }),
                total = assets.Assets.Select(e => e.Balance * e.ExchangeRate).Sum().ToString("N")
            };

            var result = new GeneratePdfOutstandingReportCommandResult
            {
                DateTime = datetime,
                FileName = $"OutstandingAssetsReport-{datetime:yyyy-MM-dd}.pdf",
                Email = email,
                Stream = await _pdfService.GetPdfStreamAsync(_configuration["ReportTemplates:OutstandingAssets"], obj, password)
            };

            if (result.Stream is null)
            {
                throw new Exception("Unable to generate PDF");
            }

            return result;
        }

        private static bool TryGetInvestorPassword(Investor investor, out string password)
        {
            password = investor.MobilePhone?.Text
                .Trim()
                .Replace(" ", string.Empty)
                .Replace("-", string.Empty);

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                return false;
            }

            password = password[^6..];
            return true;
        }

        private static bool TryGetAssets(List<OutstandingAssets> assetList, string id, out OutstandingAssets assets)
        {
            assets = assetList.FirstOrDefault(e => e.Id == id);
            return assets is not null && assets.Assets.Any(e => e.Balance > 0);
        }

        private static bool TryGetEmailAddress(Investor investor, out string email)
        {
            email = investor.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address
                    ?? investor.EmailAddresses.FirstOrDefault()?.Address;
            return !string.IsNullOrWhiteSpace(email);
        }
    }
}
