using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models.Exchange;
using Erx.Sec.Reports.Domain.Models.MySql;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands
{
    public class CreateCustomerOutstandingReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class CreateCustomerOutstandingReportCommandHandler : AsyncRequestHandler<CreateCustomerOutstandingReportCommand>
    {
        private readonly ISecConfiguration _configuration;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly ILogger _logger;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly ISecMapper _secMapper;
        private readonly SecOptions _secOptions;
        private readonly ISecRepository<Domain.Models.CustomerOutstanding> _secRepository;
        private readonly IWalletService _walletService;

        public CreateCustomerOutstandingReportCommandHandler(
            IExchangeRepository<Investor> investorRepository,
            ISecMapper secMapper,
            IWalletService walletService,
            IOptions<SecOptions> secOptions,
            ILogger logger,
            ISecRepository<Domain.Models.CustomerOutstanding> secRepository,
            IMySqlRepository mySqlRepository,
            ISecConfiguration configuration,
            IDateTimeProvider dateTimeProvider
        )
        {
            _investorRepository = investorRepository;
            _secMapper = secMapper;
            _walletService = walletService;
            _logger = logger;
            _secRepository = secRepository;
            _mySqlRepository = mySqlRepository;
            _configuration = configuration;
            _dateTimeProvider = dateTimeProvider;
            _secOptions = secOptions.Value;
        }

        protected override async Task Handle(CreateCustomerOutstandingReportCommand request, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var investors = (await _investorRepository.QueryDefinitionAsync(q => q.Where(e => e.OktaId != null), cancellationToken)).ToList();

            var endOfPreviousMonth = new DateTime(datetime.Year, datetime.Month, 1);
            var previousMonthPositions = await GetPositionsAsync(endOfPreviousMonth.AddHours(-7), investors);

            var endOfCurrentMonth = new DateTime(datetime.Year, datetime.Month, 1).AddMonths(1);
            var currentMonthPositions = await GetPositionsAsync(endOfCurrentMonth.AddHours(-7), investors);

            currentMonthPositions.AddRange(
                from previousMonthPosition in previousMonthPositions
                let currentMonthPosition = currentMonthPositions.FirstOrDefault(e =>
                    e.Position.AccountId == previousMonthPosition.Position.AccountId &&
                    e.Position.ProductId == previousMonthPosition.Position.ProductId)
                where currentMonthPosition is null
                select previousMonthPosition with
                {
                    Position = new Position
                    {
                        AccountName = previousMonthPosition.Position.AccountName,
                        Symbol = previousMonthPosition.Position.Symbol,
                        AccountId = previousMonthPosition.Position.AccountId,
                        ProductId = previousMonthPosition.Position.ProductId,
                        DebitAmount = 0,
                        CreditAmount = 0,
                        Amount = 0
                    }
                });

            stopwatch.Stop();

            _logger.Information("Total outstanding {Outstanding} - {Elapsed}", currentMonthPositions.Count, stopwatch.Elapsed);

            stopwatch.Restart();
            endOfCurrentMonth = endOfCurrentMonth.AddDays(-1);
            var currentMonthReports = (await _secRepository.QueryDefinitionAsync(
                q => q.Where(e => e.SecReportDate == endOfCurrentMonth.ToString("yyyyMMdd")),
                cancellationToken)).ToList();
            foreach (var investorPosition in currentMonthPositions)
            {
                var data = await MapAsync(investorPosition.Investor, investorPosition.Position.ProductId, investorPosition.Position.Amount, endOfCurrentMonth);

                if (data is null) continue;

                var currentReport = currentMonthReports.FirstOrDefault(e =>
                    e.CustomerCode == data.CustomerCode &&
                    e.DaAssetShortName == data.DaAssetShortName &&
                    e.DaWalletAddress == data.DaWalletAddress);
                if (currentReport is null)
                {
                    await _secRepository.CreateEntityAsync(data);

                    continue;
                }

                data.Id = currentReport.Id;
                await _secRepository.UpdateEntityAsync(data);
            }
            _logger.Information("Completed {Outstanding} - {Elapsed}", currentMonthPositions.Count, stopwatch.Elapsed);
        }

        private async Task<List<InvestorPosition>> GetPositionsAsync(DateTime utcDateTime, IEnumerable<Investor> investors)
        {
            var excludedList = (await _configuration.GetExcludedAccountIdsAsync()).ToList();
            var positions = await _mySqlRepository.GetAccountPositionsAsync(utcDateTime);
            var investorPositions =
                (
                    from position in positions
                    join investor in investors on position.AccountName equals investor.OktaId
                    orderby investor.CustomerCode
                    where position.Amount >= 0 && excludedList.All(ex => ex.Value != position.AccountId.ToString())
                    select new InvestorPosition
                    {
                        Position = position,
                        Investor = investor
                    })
                .ToList();

            return investorPositions;
        }

        private async Task<Domain.Models.CustomerOutstanding> MapAsync(Investor investor, int productId, decimal amount, DateTime reportDateTime)
        {
            var products = await _mySqlRepository.GetProductsAsync();
            var product = products.FirstOrDefault(e => e.Id == productId);

            if (product is null) return null;
            var secProduct = await _secMapper.GetAssetIdAsync(product.Id);
            var centralWallet = await _walletService.GetBusinessWalletAsync(productId);

            var customerCode = Uuid.TryParse(investor.Id, out var id) ? id.ToGuid().ToString("N") : null;
            var outstanding = new Domain.Models.CustomerOutstanding();

            outstanding.Id = Guid.NewGuid().ToString("N");
            outstanding.LicenseNumber = _secOptions.LicenseNumber;
            outstanding.DbdNumber = _secOptions.DbdNumber;
            outstanding.ReportDate = reportDateTime;
            outstanding.SecReportDate = reportDateTime.ToString("yyyyMMdd");
            outstanding.IsUpdate = false;
            outstanding.CustomerCode = string.IsNullOrWhiteSpace(customerCode) ? "N/A" : customerCode;
            outstanding.CustomerCodeAmlo = null;
            outstanding.CustomerStatus = _secMapper.GetCustomerStatus(investor.CustomerStatus);
            outstanding.CustomerType = _secMapper.GetCustomerType(investor.InvestorType);
            outstanding.IsDigitalAssetOutstanding = product.ProductType == ProductType.CryptoCurrency;
            outstanding.Investor = investor;

            if (outstanding.IsDigitalAssetOutstanding)
            {
                outstanding.DaAssetId = secProduct?.SecAssetId ?? "N/A";
                outstanding.DaAssetShortName = secProduct?.SecAssetShortName ?? "N/A";
                outstanding.DaWalletAddress = centralWallet?.Address ?? "N/A";
                outstanding.DaQuantity = amount;
                outstanding.DaAssetIsin = null;
            }
            else
            {
                outstanding.FiatAssetId = secProduct?.SecAssetId ?? "N/A";
                outstanding.FiatQuantity = amount;
            }

            return outstanding;
        }

        private record InvestorPosition
        {
            public Position Position { get; init; }
            public Investor Investor { get; init; }
        }
    }
}
