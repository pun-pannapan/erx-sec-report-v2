using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.MySql;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands.CreateTransferRecordsCommand
{
    internal class CreateTransferRecordsCommand : IRequest<CreateTransferRecordsCommandResult>
    {
        public string DateTime { get; set; }
    }

    internal class CreateTransferRecordsCommandHandler : IRequestHandler<CreateTransferRecordsCommand, CreateTransferRecordsCommandResult>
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

        public CreateTransferRecordsCommandHandler(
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

        public async Task<CreateTransferRecordsCommandResult> Handle(CreateTransferRecordsCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var datetimeUtc = datetime.AddHours(-7);
            var excludedList = await _configuration.GetExcludedAccountIdsAsync();
            var transfers = (await _mySqlRepository.GetDailyTransferTransactionsAsync(datetimeUtc, datetimeUtc.AddDays(1)))
                .Where(e => excludedList.All(ex => ex.Value != e.SenderAccountId.ToString() && ex.Value != e.ReceiverAccountId.ToString()))
                .ToList();

            await RemoveCurrentRecordsAsync(datetime.ToString("yyyyMMdd"), cancellationToken);
            var result = new CreateTransferRecordsCommandResult
            {
                Total = transfers.Count,
                Errors = new List<string>()
            };
            foreach (var transaction in transfers)
            {
                try
                {
                    var senderReport = await CreateReportAsync(transaction, TransferType.Sender);
                    var receiverReport = await CreateReportAsync(transaction, TransferType.Receiver);

                    if (senderReport is null || receiverReport is null) continue;

                    await _secRepository.CreateEntityAsync(senderReport, receiverReport);
                    result.Success++;
                }
                catch (Exception e)
                {
                    _logger.Warning(e, "Transfer {ID} error: Sender({SenderId}) Receiver({ReceiverId})", transaction.TransferId, transaction.SenderAccountId, transaction.ReceiverAccountId, transaction.Amount);
                    result.Errors.Add($"Transfer ID({transaction.TransferId}) error: Sender({transaction.SenderAccountId}) Receiver({transaction.ReceiverAccountId}) - {e.Message}");
                    result.Failed++;
                }
            }

            return result;
        }

        private async Task RemoveCurrentRecordsAsync(string datetime, CancellationToken cancellationToken)
        {
            var currentTransfers =
                (await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.SecReportDate == datetime), cancellationToken))
                .Where(e => e.TransactionNumber.StartsWith("T-"))
                .ToList();

            foreach (var currentWithdraw in currentTransfers)
            {
                await _secRepository.DeleteAsync(currentWithdraw.Id, datetime);
            }
        }

        private async Task<DtwReport> CreateReportAsync(TransferTransaction transaction, TransferType type)
        {
            var account = type == TransferType.Sender
                ? await _secMapper.GetInvestorByAccountIdAsync(transaction.SenderAccountId)
                : await _secMapper.GetInvestorByAccountIdAsync(transaction.ReceiverAccountId);

            var counterParty = type == TransferType.Receiver
                ? await _secMapper.GetInvestorByAccountIdAsync(transaction.ReceiverAccountId)
                : await _secMapper.GetInvestorByAccountIdAsync(transaction.SenderAccountId);

            if (account is null ||
                !Uuid.TryParse(account.Id, out var accountUuid) ||
                counterParty is null ||
                !Uuid.TryParse(counterParty.Id, out _)) return default;
            var accountCustomerCode = accountUuid.ToGuid().ToString("N");
            var product = await _apexService.GetProductByIdAsync(transaction.ProductId);
            var secProduct = await _secMapper.GetAssetIdAsync(product.Product);
            var dt = new DateTime(transaction.Tick).AddHours(7);

            var issuers = await _configuration.GetAsync("WalletIssuers");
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
                TransactionNumber = $"T-{transaction.TransferId}-{accountCustomerCode}",
                TransactionPurposeDetail = null,
                CustomerType = _secMapper.GetCustomerType(account.InvestorType),
                CustomerCode = accountCustomerCode,
                // todo: change to current address
                CustomerCountry = await _secMapper.GetCountryCodeAsync(account.ResidenceCountry.CountryCode),
                CustomerWalletIssuers = issuer,
                IsDigitalAsset = product.ProductType == ProductType.CryptoCurrency,
                AssetId = secProduct?.SecAssetId ?? "-",
                AssetShortName = secProduct?.SecAssetShortName ?? "-",
                TransactionPurpose = product.ProductType switch
                {
                    // transfer deposit
                    ProductType.NationalCurrency when type is TransferType.Receiver => "41",
                    // transfer withdraw
                    ProductType.NationalCurrency when type is TransferType.Sender => "31",
                    // transfer deposit
                    ProductType.CryptoCurrency when type is TransferType.Receiver => "43",
                    // transfer withdraw
                    ProductType.CryptoCurrency when type is TransferType.Sender => "33",
                    _ => throw new ArgumentOutOfRangeException()
                },
                Quantity = transaction.Amount,
                FeeAmount = 0,
                FeeThaiBaht = 0,
                FeeCurrency = product.Product,
                DestinationIdentityType = _secMapper.GetCustomerType(account.InvestorType)
            };

            // for revenue sharing case only!
            if (product.Product == "THB")
            {
                report.TransactionPurposeDetail = "Revenue sharing";
                report.DestinationBankAccountNumber = "4320563449";
                report.DestinationBankCode = "014";
                report.DestinationBankShortName = "SICOTHBK";
                report.DestinationCountry = "0102100218";
                return report;
            }

            if (product.ProductType == ProductType.NationalCurrency)
            {
                var bank = account.BankAccounts?.FirstOrDefault(e => e.IsPrimary);
                var bankCode = bank?.BankCode;
                var bankShortName = bank is null ? null : await _secMapper.GetBankShortNameAsync(bank.BankCode);
                report.DestinationBankAccountNumber = bank?.AccountNumber.Trim() ?? "-";
                report.DestinationBankCode = bankCode?.Trim() ?? "-";
                report.DestinationBankShortName = bankShortName?.Trim() ?? "-";
                report.DestinationCountry = bank is null ? "-" : await _secMapper.GetCountryCodeAsync(bank.Country) ?? "-";
                return report;
            }

            var coldWallet = await _walletService.GetBusinessWalletAsync(product.ProductId);
            var fromWallet = await _walletService.GetInvestorWalletAsync(account.OktaId, product.ProductId);
            var toWallet = await _walletService.GetInvestorWalletAsync(counterParty.OktaId, product.ProductId);
            report.CustomerWalletAddress = fromWallet is null ? coldWallet.Address : fromWallet.Address;
            report.DestinationWalletAddress = toWallet is null ? coldWallet.Address : toWallet.Address;

            return report;
        }

        private enum TransferType
        {
            Sender,
            Receiver
        }
    }
}
