using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class GenerateDepositTransferWithdrawCommand : IRequest<DtwReport>
    {
        public AccountTransactionMessage AccountTransactionMessage { get; set; }
        public Investor Investor { get; set; }
        public string CustomerCode { get; set; }
        public ApexProduct ApexProduct { get; set; }
    }

    internal class GenerateDepositTransferWithdrawCommandHandler : IRequestHandler<GenerateDepositTransferWithdrawCommand, DtwReport>
    {
        private readonly ISecMapper _secMapper;
        private readonly SecOptions _secOptions;

        public GenerateDepositTransferWithdrawCommandHandler(ISecMapper secMapper, IOptions<SecOptions> secOptions)
        {
            _secMapper = secMapper;
            _secOptions = secOptions.Value;
        }

        public async Task<DtwReport> Handle(GenerateDepositTransferWithdrawCommand request, CancellationToken cancellationToken)
        {
            var message = request.AccountTransactionMessage;
            var secProduct = await _secMapper.GetAssetIdAsync(message.ProductId);
            var datetime = new DateTime(message.Header.TimeStamp).AddHours(7);
            var report = new DtwReport
            {
                Id = Guid.NewGuid().ToString("N"),
                LicenseNumber = _secOptions.LicenseNumber,
                DbdNumber = _secOptions.DbdNumber,
                ReportDateTime = datetime,
                CreateDateTime = datetime,
                SecReportDate = datetime.ToString("yyyyMMdd"),
                CustomerCodeAmlo = null,
                TransactionDateTime = datetime,
                TransactionNumber = request.AccountTransactionMessage.TransactionReferenceType switch
                {
                    TransactionReferenceType.Deposit => $"D-{message.TransactionId}-{request.CustomerCode}",
                    TransactionReferenceType.Transfer => $"T-{message.TransactionId}-{request.CustomerCode}",
                    TransactionReferenceType.Withdraw => $"W-{message.TransactionId}-{request.CustomerCode}",
                    _ => "N/A"
                },
                TransactionPurposeDetail = null,
                CustomerType = _secMapper.GetCustomerType(request.Investor.InvestorType),
                CustomerCode = request.CustomerCode,
                // todo: change to current address
                CustomerCountry = await _secMapper.GetCountryCodeAsync(request.Investor.ResidenceCountry.CountryCode),
                CustomerWalletIssuers = _secOptions.Issuers,
                IsDigitalAsset = request.ApexProduct.ProductType == ProductType.CryptoCurrency,
                AssetId = secProduct?.SecAssetId ?? "-",
                AssetShortName = secProduct?.SecAssetShortName ?? "-",
                TransactionPurpose = request.ApexProduct.ProductType switch
                {
                    ProductType.NationalCurrency when
                        message.TransactionReferenceType is TransactionReferenceType.Deposit => "41",
                    ProductType.NationalCurrency when
                        message.TransactionReferenceType is TransactionReferenceType.Withdraw => "31",

                    ProductType.CryptoCurrency when
                        message.TransactionReferenceType is TransactionReferenceType.Deposit => "43",
                    ProductType.CryptoCurrency when
                        message.TransactionReferenceType is TransactionReferenceType.Withdraw => "33",

                    ProductType.NationalCurrency when // transfer deposit
                        message.TransactionReferenceType is TransactionReferenceType.Transfer && message.CR > 0 => "41",
                    ProductType.NationalCurrency when // transfer withdraw
                        message.TransactionReferenceType is TransactionReferenceType.Transfer && message.DR > 0 => "31",

                    ProductType.CryptoCurrency when // transfer deposit
                        message.TransactionReferenceType is TransactionReferenceType.Transfer && message.CR > 0 => "43",
                    ProductType.CryptoCurrency when // transfer withdraw
                        message.TransactionReferenceType is TransactionReferenceType.Transfer && message.DR > 0 => "33",
                    _ => "NA"
                },
                Quantity = message.TransactionType == TransactionType.Other ? message.CR > 0 ? message.CR : message.DR : 0,
                FeeAmount = message.TransactionType == TransactionType.Fee ? message.CR > 0 ? message.CR : message.DR : 0,
                FeeThaiBaht = message.TransactionType == TransactionType.Fee ? message.CR > 0 ? message.CR : message.DR : 0,
                FeeCurrency = request.ApexProduct.Product,

                AccountTransactionMessage = message,

                DestinationIdentityType = _secMapper.GetCustomerType(request.Investor.InvestorType)
            };
            return report;
        }
    }
}
