using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Commands
{
    public class CreateBusinessWalletsReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class CreateBusinessWalletsReportCommandHandler : AsyncRequestHandler<CreateBusinessWalletsReportCommand>
    {
        private readonly ISecMapper _secMapper;
        private readonly SecOptions _secOptions;
        private readonly IWalletService _walletService;
        private readonly ISecRepository<Domain.Models.BusinessWallet> _secRepository;

        public CreateBusinessWalletsReportCommandHandler(
            ISecMapper secMapper,
            IOptions<SecOptions> secOptions,
            IWalletService walletService,
            ISecRepository<Domain.Models.BusinessWallet> secRepository)
        {
            _secMapper = secMapper;
            _walletService = walletService;
            _secRepository = secRepository;
            _secOptions = secOptions.Value;
        }

        protected override async Task Handle(CreateBusinessWalletsReportCommand request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var toDateTime = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1);
            var fromDateTime = new DateTime(datetime.Year, datetime.Month, 1);

            var walletsQuery = await _walletService.GetBusinessWalletsAsync();
            var wallets = walletsQuery
                .Where(e => e.CreateDateTime >= fromDateTime && e.CreateDateTime < toDateTime)
                .ToList();
            foreach (var wallet in wallets)
            {
                var data = await MapAsync(wallet, toDateTime.AddDays(-1));
                var currentDataQuery = await _secRepository.QueryDefinitionAsync(
                    q => q.Where(e =>
                        e.SecReportDate == data.SecReportDate &&
                        e.WalletAddress.ProductId == data.WalletAddress.ProductId &&
                        e.WalletAddress.Address == data.WalletAddress.Address),
                    cancellationToken);
                var currentData = currentDataQuery.FirstOrDefault();
                if (currentData is null)
                {
                    await _secRepository.CreateEntityAsync(data);
                    continue;
                }

                data.Id = currentData.Id;
                await _secRepository.UpdateEntityAsync(data);
            }
        }

        private async Task<Domain.Models.BusinessWallet> MapAsync(WalletAddress wallet, DateTime toDateTime)
        {
            var businessWallet = new Domain.Models.BusinessWallet
            {
                Id = Guid.NewGuid().ToString("N"),
                LicenseNumber = _secOptions.LicenseNumber,
                DbdNumber = _secOptions.DbdNumber,
                SecReportDate = toDateTime.ToString("yyyyMMdd"),
                IsUpdate = wallet.CreateDateTime.Month != toDateTime.Month,
                IsWalletForCus = wallet.WalletType != WalletType.Gas,
                WalletAddress = wallet
            };

            var asset = await _secMapper.GetAssetIdAsync(wallet.ProductId);
            if (businessWallet.IsWalletForCus)
            {
                businessWallet.ReportDate = wallet.CreateDateTime;
                businessWallet.CustomerWalletIsSmartWallet = wallet.IsSmartContract;
                businessWallet.CustomerWalletSmartContractAddress = wallet.IsSmartContract ? wallet.Address ?? "N/A" : null;
                businessWallet.CustomerWalletType = wallet.IsExternalWallet ? "30" : "10";
                businessWallet.CustomerWalletFlag = _secMapper.GetWalletFlag(wallet.WalletType);
                businessWallet.CustomerWalletFlagDetail = null;
                businessWallet.CustomerWalletCreatedDate = wallet.CreateDateTime;
                businessWallet.CustomerWalletAddress = wallet.Address ?? "N/A";
                businessWallet.CustomerWalletAssetId = asset?.SecAssetId ?? "N/A";
                businessWallet.CustomerWalletAssetShortName = asset?.SecAssetShortName ?? "N/A";
                businessWallet.CustomerWalletAssetIsin = null;
            }
            else
            {
                businessWallet.BusinessWalletFlag = _secMapper.GetWalletFlag(wallet.WalletType);
                businessWallet.BusinessWalletFlagDetail = null;
                businessWallet.BusinessWalletCreatedDate = wallet.CreateDateTime;
                businessWallet.BusinessWalletAddress = wallet.Address ?? "N/A";
                businessWallet.BusinessWalletAssetId = asset?.SecAssetShortName ?? "N/A"; ;
                businessWallet.BusinessWalletAssetShortName = null;
            }

            return businessWallet;
        }
    }
}
