using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands.CreateWithdrawRecordsCommand
{
    internal class CreateWithdrawRecordsCommand : IRequest<CreateWithdrawRecordsCommandResult>
    {
        public string DateTime { get; set; }
    }

    internal class CreateWithdrawRecordsCommandHandler : IRequestHandler<CreateWithdrawRecordsCommand, CreateWithdrawRecordsCommandResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecRepository<DtwReport> _secRepository;
        private readonly SecOptions _secOptions;
        private readonly ISecMapper _secMapper;
        private readonly ISecConfiguration _configuration;
        private readonly IApexService _apexService;
        private readonly IWalletService _walletService;
        private readonly ILogger _logger;

        public CreateWithdrawRecordsCommandHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            ISecRepository<DtwReport> secRepository,
            IOptions<SecOptions> secOptions,
            ISecMapper secMapper,
            ISecConfiguration configuration,
            IApexService apexService,
            IWalletService walletService,
            ILogger logger)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _secRepository = secRepository;
            _secOptions = secOptions.Value;
            _secMapper = secMapper;
            _configuration = configuration;
            _apexService = apexService;
            _walletService = walletService;
            _logger = logger;
        }

        public async Task<CreateWithdrawRecordsCommandResult> Handle(CreateWithdrawRecordsCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var datetimeUtc = datetime.AddHours(-7);
            var excludedList = await _configuration.GetExcludedAccountIdsAsync();
            var withdraws = (await _mySqlRepository.GetDailyWithdrawTransactionsAsync(datetimeUtc, datetimeUtc.AddDays(1)))
                .Where(e => excludedList.All(ex => ex.Value != e.AccountId.ToString()))
                .OrderBy(e => e.Tick)
                .ToList();

            await RemoveCurrentRecordsAsync(datetime.ToString("yyyyMMdd"), cancellationToken);
            var result = new CreateWithdrawRecordsCommandResult
            {
                Total = withdraws.Count,
                Errors = new List<string>()
            };
            var issuers = await _configuration.GetAsync("WalletIssuers");
            foreach (var transaction in withdraws)
            {
                try
                {
                    var investor = await _secMapper.GetInvestorByAccountIdAsync(transaction.AccountId);
                    if (investor is null || !Uuid.TryParse(investor.Id, out var uuid)) continue;
                    var customerCode = uuid.ToGuid().ToString("N");
                    var product = await _apexService.GetProductByIdAsync(transaction.ProductId);
                    var secProduct = await _secMapper.GetAssetIdAsync(product.Product);
                    var dt = new DateTime(transaction.Tick).AddHours(7);
                    var issuer = issuers
                                     ?.FirstOrDefault(e => e.Description == product.ProductFullName)
                                     ?.Value.Split(",").ToList()
                                 ??
                                 _secOptions.Issuers;
                    var report = new DtwReport
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        LicenseNumber = _secOptions.LicenseNumber,
                        DbdNumber = _secOptions.DbdNumber,
                        ReportDateTime = dt,
                        CreateDateTime = dt,
                        SecReportDate = dt.ToString("yyyyMMdd"),
                        CustomerCodeAmlo = null,
                        TransactionDateTime = dt,
                        TransactionNumber = $"W-{transaction.WithdrawTicketId}-{customerCode}",
                        TransactionPurposeDetail = null,
                        CustomerType = _secMapper.GetCustomerType(investor.InvestorType),
                        CustomerCode = customerCode,
                        // todo: change to current address
                        CustomerCountry = await _secMapper.GetCountryCodeAsync(investor.ResidenceCountry.CountryCode),
                        CustomerWalletIssuers = issuer,
                        IsDigitalAsset = product.ProductType == ProductType.CryptoCurrency,
                        AssetId = secProduct?.SecAssetId ?? "-",
                        AssetShortName = secProduct?.SecAssetShortName ?? "-",
                        TransactionPurpose = product.ProductType switch
                        {
                            ProductType.NationalCurrency => "31",
                            ProductType.CryptoCurrency => "33",
                            _ => throw new ArgumentOutOfRangeException()
                        },
                        Quantity = transaction.Amount + transaction.FeeAmount,
                        FeeAmount = transaction.FeeAmount,
                        FeeThaiBaht = transaction.FeeAmount,
                        FeeCurrency = product.Product,
                        DestinationIdentityType = _secMapper.GetCustomerType(investor.InvestorType)
                    };

                    if (product.ProductType == ProductType.NationalCurrency)
                    {
                        var bank = investor.BankAccounts?.FirstOrDefault(e => e.IsPrimary);
                        var bankCode = bank?.BankCode;
                        var bankShortName = bank is null ? null : await _secMapper.GetBankShortNameAsync(bank.BankCode);
                        report.DestinationBankAccountNumber = bank?.AccountNumber.Trim() ?? "-";
                        report.DestinationBankCode = bankCode?.Trim() ?? "-";
                        report.DestinationBankShortName = bankShortName?.Trim() ?? "-";
                        report.DestinationCountry = bank is null ? "-" : await _secMapper.GetCountryCodeAsync(bank.Country) ?? "-";
                    }

                    if (transaction.WithdrawTransactionDetail is not null || transaction.WithdrawTemplateForm is not null)
                    {
                        var externalWalletAddress = "-";
                        if (!string.IsNullOrWhiteSpace(transaction.WithdrawTransactionDetail?.ExternalAddress))
                        {
                            externalWalletAddress = transaction.WithdrawTransactionDetail.ExternalAddress;
                        }
                        else if (!string.IsNullOrWhiteSpace(transaction.WithdrawTemplateForm?.ExternalAddress))
                        {
                            externalWalletAddress = transaction.WithdrawTemplateForm.ExternalAddress;
                        }

                        report.DestinationWalletAddress = externalWalletAddress;

                        var investorWallet = await _walletService.GetInvestorWalletAsync(investor.OktaId, product.ProductId);
                        report.CustomerWalletAddress = investorWallet?.Address ?? "-";
                    }

                    await _secRepository.CreateEntityAsync(report);
                    result.Success++;
                }
                catch (Exception e)
                {
                    _logger.Warning(e, "Withdraw {ID} error: AccountId({AccountId})", transaction.WithdrawTicketId, transaction.AccountId);
                    result.Errors.Add($"Withdraw ID({transaction.WithdrawTicketId}) error: Account ID({transaction.AccountId}) - {e.Message}");
                    result.Failed++;
                }
            }

            return result;
        }

        private async Task RemoveCurrentRecordsAsync(string datetime, CancellationToken cancellationToken)
        {
            var currentWithdraws =
                (await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.SecReportDate == datetime), cancellationToken))
                .Where(e => e.TransactionNumber.StartsWith("W-"))
                .ToList();

            foreach (var currentWithdraw in currentWithdraws)
            {
                await _secRepository.DeleteAsync(currentWithdraw.Id, datetime);
            }
        }
    }
}
