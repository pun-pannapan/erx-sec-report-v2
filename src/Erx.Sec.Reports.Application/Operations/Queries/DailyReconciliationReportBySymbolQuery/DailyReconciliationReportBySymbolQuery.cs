using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX.Axis.Data;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Queries.DailyReconciliationReportBySymbolQuery
{
    public class DailyReconciliationReportBySymbolQuery : IRequest<List<DailyReconciliationReportBySymbolQueryResult>>
    {
        public string DateTime { get; set; }
        public string Symbol { get; set; }
        public List<Investor> Investors { get; set; }
    }

    internal class DailyReconciliationReportBySymbolQueryHandler : IRequestHandler<DailyReconciliationReportBySymbolQuery, List<DailyReconciliationReportBySymbolQueryResult>>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _investorRepository;

        public DailyReconciliationReportBySymbolQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> investorRepository)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _investorRepository = investorRepository;
        }

        public async Task<List<DailyReconciliationReportBySymbolQueryResult>> Handle(DailyReconciliationReportBySymbolQuery request, CancellationToken cancellationToken)
        {
            var products = await _mySqlRepository.GetProductsAsync();
            var product = products.FirstOrDefault(e => string.Equals(e.Symbol, request.Symbol, StringComparison.InvariantCultureIgnoreCase));
            if (product is null) return default;
            var investors = request.Investors;
            if (investors is null || !investors.Any())
            {
                var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                    f.AccountOpenedDate != null &&
                    f.AccountClosedDate == null &&
                    f.RejectReason == null &&
                    !f.IsRejectEmailSent), cancellationToken);
                investors = query.Where(e =>
                        e.Approve2 == null ||
                        (e.Approve2 != null && e.Approve2.ApproveStatus != ApproveStatus.Rejected))
                    .ToList();
            }
            var fromDateTime = _dateTimeProvider.Parse(request.DateTime).AddHours(-7);
            var toDateTime = fromDateTime.AddDays(1);
            var reports = await _mySqlRepository.GetDailyTokenReconciliationReportAsync(fromDateTime, toDateTime, product.Id);

            var results = (from investor in investors
                           join report in reports on investor.OktaId equals report.OktaId into rr
                           from reconciliationReport in rr.DefaultIfEmpty()
                           let email = investor.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address ?? investor.EmailAddresses.FirstOrDefault()?.Address
                           let name = investor.IsCorporate ? investor.CorporateNameEn : $"{investor.GivenName} {investor.FamilyName}"
                           let withdrawalFeeVat = ((reconciliationReport?.WithdrawalFee ?? 0) * 7) / 107
                           let commissionVat = ((reconciliationReport?.Fee ?? 0) * 7) / 107
                           select new DailyReconciliationReportBySymbolQueryResult
                           {
                               OktaId = investor.OktaId,
                               EmailAddress = email,
                               InvestorId = investor.Id,
                               CustomerName = name,

                               Fee = reconciliationReport?.Fee ?? default,
                               WithdrawalFee = reconciliationReport?.WithdrawalFee ?? default,
                               AccountId = reconciliationReport?.AccountId.ToString() ?? "N/A",
                               Vat = withdrawalFeeVat + commissionVat,
                               WithdrawalFeeExcludeVat = (reconciliationReport?.WithdrawalFee ?? 0) - withdrawalFeeVat,
                               FeeExcludeVat = (reconciliationReport?.Fee ?? 0) - commissionVat,
                               Withdraw = reconciliationReport?.Withdraw ?? default,
                               Buy = reconciliationReport?.Buy ?? default,
                               CurrentBalance = reconciliationReport?.CurrentBalance ?? default,
                               Deposit = reconciliationReport?.Deposit ?? default,
                               PreviousBalance = reconciliationReport?.PreviousBalance ?? default,
                               Sell = reconciliationReport?.Sell ?? default,
                               TransferIn = reconciliationReport?.TransferIn ?? default,
                               TransferOut = reconciliationReport?.TransferOut ?? default
                           }).OrderBy(e => e.EmailAddress).ToList();

            return results;
        }
    }
}
