using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands
{
    public class CreateCustomerWalletsReportCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class CreateCustomerWalletsReportCommandHandler : IRequestHandler<CreateCustomerWalletsReportCommand, bool>
    {
        private readonly ILogger _logger;
        private readonly IExchangeRepository<Investor> _repository;
        private readonly ISecRepository<Domain.Models.CustomerWallet> _secRepository;
        private readonly IWalletService _walletService;
        private readonly ISecMapper _secMapper;
        private readonly IOptions<SecOptions> _secOptions;
        private readonly ISecConfiguration _configuration;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateCustomerWalletsReportCommandHandler(
            ILogger logger,
            IExchangeRepository<Investor> repository,
            ISecRepository<Domain.Models.CustomerWallet> secRepository,
            IWalletService walletService,
            ISecMapper secMapper,
            ISecConfiguration configuration,
            IDateTimeProvider dateTimeProvider,
            IOptions<SecOptions> secOptions)
        {
            _logger = logger;
            _repository = repository;
            _secRepository = secRepository;
            _walletService = walletService;
            _secMapper = secMapper;
            _configuration = configuration;
            _dateTimeProvider = dateTimeProvider;
            _secOptions = secOptions;
        }

        public async Task<bool> Handle(CreateCustomerWalletsReportCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var fromDateTime = new DateTime(datetime.Year, datetime.Month, 1);
            var toDateTime = fromDateTime.AddMonths(1);
            var wallets = (await CreateWalletRecordsAsync(fromDateTime, toDateTime, cancellationToken))
                .OrderBy(e => e.CustomerCode)
                .ToList();

            List<Domain.Models.CustomerWallet> customerWallets = default;
            var currentCustomerCode = string.Empty;
            async Task<List<Domain.Models.CustomerWallet>> GetCustomerWalletsAsync(string customerCode)
            {
                if (currentCustomerCode == customerCode) return customerWallets;

                currentCustomerCode = customerCode;
                customerWallets = (await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.CustomerCode == customerCode), cancellationToken)).ToList();
                return customerWallets;
            }

            foreach (var wallet in wallets)
            {
                var current = wallets.IndexOf(wallet);
                _logger.Information("({Current}/{Total}) Creating customer wallet records for {Investor}", current, wallets.Count, wallet.CustomerCode);
                var reportedWallets = await GetCustomerWalletsAsync(wallet.CustomerCode);
                var isInvestorWalletExists = reportedWallets
                    .Any(f => f.CustomerCode == wallet.CustomerCode &&
                              f.WalletAddress == wallet.InvestorWallet.Wallet.WalletAddress &&
                              f.BusinessWalletAddress == wallet.InvestorWallet.Wallet.BusinessWalletAddress &&
                              f.AssetId == wallet.InvestorWallet.Wallet.AssetId &&
                              f.ReportDate < wallet.InvestorWallet.ReportDateTime);
                if (!isInvestorWalletExists && wallet.InvestorWallet is not null)
                {
                    await _secRepository.UpdateEntityAsync(wallet.InvestorWallet.Wallet);
                }

                if (wallet.BusinessWallet is null ||
                    (wallet.InvestorWallet is not null &&
                     wallet.InvestorWallet.Wallet.Id == wallet.BusinessWallet.Wallet.Id)) continue;

                var isBusinessWalletExists = reportedWallets
                    .Any(f => f.CustomerCode == wallet.CustomerCode &&
                              f.WalletAddress == wallet.BusinessWallet.Wallet.WalletAddress &&
                              f.BusinessWalletAddress == wallet.BusinessWallet.Wallet.BusinessWalletAddress &&
                              f.AssetId == wallet.BusinessWallet.Wallet.AssetId &&
                              f.ReportDate < wallet.BusinessWallet.ReportDateTime);
                if (!isBusinessWalletExists && wallet.BusinessWallet is not null)
                {
                    await _secRepository.UpdateEntityAsync(wallet.BusinessWallet.Wallet);
                }
            }

            _logger.Information("Customer wallets report completed");
            return true;
        }

        private async Task<List<WalletRecord>> CreateWalletRecordsAsync(DateTime fromDateTime, DateTime toDateTime, CancellationToken cancellationToken)
        {
            var wallets = (await _walletService.GetInvestorWalletsAsync(fromDateTime, toDateTime)).ToList();
            var reportedWalletsTask = _secRepository.QueryDefinitionAsync(e =>
                e.Where(f => f.ReportDate >= fromDateTime && f.ReportDate < toDateTime), cancellationToken);
            var accountIds = wallets.Select(e => e.Username).Distinct().ToList();
            var excludedList = (await _configuration.GetExcludedInvestorIdsAsync()).ToList();
            var investors = (await _repository.QueryAsync(e =>
                    e.EmailAddresses != null &&
                    e.EmailAddresses.Any() &&
                    !e.IsRejectEmailSent &&
                    e.RejectReason == null &&
                    e.AccountOpenedDate != null &&
                    e.AccountClosedDate == null &&
                    accountIds.Any(f => f == e.OktaId)))
                .Where(e => excludedList.All(f => f.Value != e.Id))
                .ToList();

            var reportedWallets = new ConcurrentBag<Domain.Models.CustomerWallet>(await reportedWalletsTask);

            var remainingInvestors = (
                from investor in investors
                let customerCode = Uuid.Parse(investor.Id).ToGuid().ToString("N")
                let investorWallets = wallets.Where(e => e.Username == investor.OktaId).ToList()
                where investorWallets.Any()
                select new
                {
                    Investor = investor,
                    Wallets =
                        from x in investorWallets
                        select new
                        {
                            ReportDateTime = x.CreateDateTime,
                            Wallet = x
                        }
                }).ToList();

            _logger.Information("Remaining investors: {Count}", remainingInvestors.Count);

            var result = new ConcurrentBag<WalletRecord>();

            async Task CreateRecordAsync(Investor investor, WalletAddress wallet, DateTime reportDateTime)
            {
                var record = new WalletRecord { CustomerCode = Uuid.TryParse(investor.Id, out var id) ? id.ToGuid().ToString("N") : null };
                result.Add(record);
                var investorWalletModel = await MapAsync(investor, wallet, reportDateTime, false);
                if (investorWalletModel is not null)
                {
                    var currentMonth = reportedWallets.FirstOrDefault(f => f.CustomerCode == investorWalletModel.CustomerCode &&
                                                                           f.WalletAddress == investorWalletModel.WalletAddress &&
                                                                           f.BusinessWalletAddress == investorWalletModel.BusinessWalletAddress &&
                                                                           f.AssetId == investorWalletModel.AssetId &&
                                                                           f.SecReportDate == reportDateTime.ToString("yyyyMMdd"));
                    if (currentMonth is not null)
                        investorWalletModel.Id = currentMonth.Id;
                    reportedWallets.Add(investorWalletModel);
                    record.InvestorWallet = new WalletInformation
                    {
                        ReportDateTime = reportDateTime,
                        Wallet = investorWalletModel
                    };
                }

                var businessWallet = await _walletService.GetBusinessWalletAsync(wallet.ProductId);
                if (businessWallet is null || reportedWallets.Any(e => e.WalletAddress == businessWallet.Address)) return;

                var businessWalletModel = await MapAsync(investor, businessWallet, reportDateTime, true);
                if (businessWalletModel is null) return;

                {
                    var currentMonth = reportedWallets.FirstOrDefault(f => f.CustomerCode == businessWalletModel.CustomerCode &&
                                                                           f.WalletAddress == businessWalletModel.WalletAddress &&
                                                                           f.BusinessWalletAddress == businessWalletModel.BusinessWalletAddress &&
                                                                           f.AssetId == businessWalletModel.AssetId &&
                                                                           f.SecReportDate == reportDateTime.ToString("yyyyMMdd"));

                    if (currentMonth is not null)
                        businessWalletModel.Id = currentMonth.Id;
                    reportedWallets.Add(businessWalletModel);
                    record.BusinessWallet = new WalletInformation
                    {
                        ReportDateTime = reportDateTime,
                        Wallet = businessWalletModel
                    };
                }
            }

            foreach (var investor in remainingInvestors)
            {
                var current = remainingInvestors.IndexOf(investor);
                _logger.Information("({Current}/{Total}) Creating {Count} wallets for {Id}", current, remainingInvestors.Count, investor.Wallets.Count(), investor.Investor.Id);
                foreach (var wallet in investor.Wallets)
                {
                    await CreateRecordAsync(investor.Investor, wallet.Wallet, wallet.ReportDateTime);
                }
            }

            return result.ToList();
        }

        private async Task<Domain.Models.CustomerWallet> MapAsync(Investor investor, WalletAddress wallet, DateTime reportDateTime, bool isCentralWallet)
        {
            if (wallet is null || string.IsNullOrWhiteSpace(wallet.Address)) return null;
            var customerCode = Uuid.TryParse(investor.Id, out var id) ? id.ToGuid().ToString("N") : null;
            var asset = await _secMapper.GetAssetIdAsync(wallet.TokenType);
            var centralWallet = await _walletService.GetBusinessWalletAsync(wallet.ProductId);
            var customerWallet = new Domain.Models.CustomerWallet();

            customerWallet.Id = Uuid.NewUuid().ToString();
            customerWallet.LicenseNumber = _secOptions.Value.LicenseNumber;
            customerWallet.DbdNumber = _secOptions.Value.DbdNumber;
            customerWallet.SecReportDate = reportDateTime.ToString("yyyyMMdd");
            customerWallet.ReportDate = reportDateTime;
            customerWallet.IsUpdate = false;
            customerWallet.CustomerCode = string.IsNullOrWhiteSpace(customerCode) ? "N/A" : customerCode;
            customerWallet.CustomerCodeAmlo = null;
            customerWallet.WalletType = wallet.IsExternalWallet ? "30" : "10";
            customerWallet.IsDepositWallet = true;
            customerWallet.WalletFlag = _secMapper.GetWalletFlag(wallet.WalletType);
            customerWallet.IsGenByBusiness = true;
            customerWallet.RegisteredDate = reportDateTime;
            customerWallet.WalletIssuer = await _configuration.GetWalletIssuersAsync(wallet.TokenType) ?? _secOptions.Value.Issuers;
            customerWallet.WalletAddress = wallet.Address ?? "N/A";
            customerWallet.AssetId = asset?.SecAssetId ?? "N/A";
            customerWallet.AssetShortName = asset?.SecAssetShortName ?? "N/A";
            customerWallet.AssetIsin = null;

            customerWallet.BusinessWalletFlag = centralWallet is null ? "N/A" : _secMapper.GetWalletFlag(centralWallet.WalletType);
            customerWallet.BusinessWalletFlagDetail = null;
            customerWallet.BusinessWalletAddress = centralWallet is null ? "N/A" : centralWallet.Address;

            customerWallet.Investor = investor;
            customerWallet.Address = wallet;
            customerWallet.CreateDateTime = DateTimeOffset.UtcNow;

            return customerWallet;
        }

        private record WalletRecord
        {
            public string CustomerCode { get; set; }
            public WalletInformation InvestorWallet { get; set; }
            public WalletInformation BusinessWallet { get; set; }
        }

        private record WalletInformation
        {
            public DateTime ReportDateTime { get; init; }
            public Domain.Models.CustomerWallet Wallet { get; init; }
        }
    }
}
