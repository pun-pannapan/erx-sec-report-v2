using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX.Axis.Data;
using GreatFriends.ThaiBahtText;
using MediatR;
using NumericWordsConversion;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.GenerateTaxInvoiceCommand
{
    public class GenerateTaxInvoiceCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class GenerateTaxInvoiceCommandHandler : IRequestHandler<GenerateTaxInvoiceCommand, bool>
    {
        private readonly IMediator _mediator;
        private readonly IMySqlRepository _repository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorTaxInvoice> _taxInvoiceRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GenerateTaxInvoiceCommandHandler(
            IMediator mediator,
            IMySqlRepository repository,
            IExchangeRepository<Investor> investorRepository,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<InvestorTaxInvoice> taxInvoiceRepository)
        {
            _mediator = mediator;
            _repository = repository;
            _investorRepository = investorRepository;
            _dateTimeProvider = dateTimeProvider;
            _taxInvoiceRepository = taxInvoiceRepository;
        }

        public async Task<bool> Handle(GenerateTaxInvoiceCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var fromDateTimeUtc = datetime.AddHours(-7);
            var toDateTimeUtc = fromDateTimeUtc.AddDays(1);
            var prefix = $"RT-{datetime:yyyyMM}";
            var currentDateInvoices = await _taxInvoiceRepository.QueryDefinitionAsync(e => e.Where(f =>
                                                    f.IssueDate == request.DateTime
                                                    && f.Id.StartsWith(prefix)), cancellationToken);
            if (currentDateInvoices.Any()) throw new Exception($"Tax invoices for {request.DateTime} already created");

            var accountIds = await _repository.GetAccountIdsDictionaryAsync();
            var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                f.AccountOpenedDate != null &&
                f.AccountClosedDate == null &&
                f.RejectReason == null &&
                !f.IsRejectEmailSent), cancellationToken);
            var investors = query.Where(e => e.Approve2 == null || (e.Approve2 != null && e.Approve2.ApproveStatus != ApproveStatus.Rejected)).ToList();
            var records = await _repository.GetTradingFeeTaxInvoiceAsync(fromDateTimeUtc, toDateTimeUtc, 0);
            var recordGroups = records.GroupBy(e => e.AccountId).ToList();

            foreach (var investor in investors)
            {
                if (!accountIds.TryGetValue(investor.OktaId, out var accountId)) continue;
                var transactions = recordGroups.FirstOrDefault(e => e.Key == accountId)?.ToList();
                if (transactions is null) continue;

                var sequenceNumber = await _mediator.Send(new SequenceNumberCommand.SequenceNumberCommand
                {
                    Prefix = prefix,
                    SequenceNumberType = SequenceNumberType.TaxInvoice
                }, cancellationToken);

                var totalBuy = transactions.Where(e => e.Side == Side.Buy).Sum(e => e.NetAmount);
                var totalSell = transactions.Where(e => e.Side == Side.Sell).Sum(e => e.NetAmount);
                var totalNetAmount = totalSell - totalBuy;
                var totalFee = transactions.Sum(e => e.FeeExcludeVat);

                var isWithholdingTaxRequired = investor.IsCorporate && datetime >= new DateTime(2022, 04, 01);
                var withHoldingTax = isWithholdingTaxRequired ? (totalFee * 3) / 100 : 0m;
                var totalNetAmountAfterTax = Math.Abs(totalNetAmount) - withHoldingTax;

                var emailAddress = investor.EmailAddresses?.FirstOrDefault(e => e.IsPrimary)?.Address
                                   ?? investor.EmailAddresses?.FirstOrDefault()?.Address;
                await _taxInvoiceRepository.CreateEntityAsync(new InvestorTaxInvoice
                {
                    Id = $"{prefix}{datetime:dd}-{sequenceNumber.ToString().PadLeft(5, '0')}",
                    IssueDate = datetime.ToString("yyyy-MM-dd"),
                    InvestorId = investor.Id,
                    IsDownloaded = false,
                    TaxInvoices = transactions,
                    IssuedDateTime = datetime,
                    LastModifiedDateTime = _dateTimeProvider.UtcNow,
                    IsVoided = false,
                    TotalBuyAmount = transactions.Where(e => e.Side == Side.Buy).Sum(e => e.NetAmount),
                    TotalSellAmount = transactions.Where(e => e.Side == Side.Sell).Sum(e => e.NetAmount),
                    TotalFee = totalFee,
                    TotalVat = transactions.Sum(e => e.FeeVat),
                    TotalNetAmount = totalNetAmount,
                    TotalNetAmountWordEn = Math.Abs(totalNetAmount).ToCurrencyWords(),
                    TotalNetAmountWordTh = Math.Abs(totalNetAmount).ThaiBahtText(),
                    TotalWithholdingTax = withHoldingTax,
                    TotalNetAmountAfterTax = totalNetAmountAfterTax,
                    TotalNetAmountAfterTaxWordEn = Math.Abs(totalNetAmountAfterTax).ToCurrencyWords(),
                    TotalNetAmountAfterTaxWordTh = Math.Abs(totalNetAmountAfterTax).ThaiBahtText(),
                    IsCorporate = investor.IsCorporate,
                    IsWithholdingTaxRequired = isWithholdingTaxRequired,
                    Address = investor.OtherAddress?.FormattedAddress,
                    FullName = investor.IsCorporate
                        ? string.IsNullOrWhiteSpace(investor.CorporateNameTh) ? investor.CorporateNameEn : investor.CorporateNameTh
                        : investor.Nationality == "Thailand" &&
                          !string.IsNullOrWhiteSpace(investor.ThailandIdCardName) &&
                          !string.IsNullOrWhiteSpace(investor.ThailandIdCardLastName)
                            ? $"{investor.ThailandIdCardName} {investor.ThailandIdCardLastName}"
                            : investor.FullName,
                    TaxId = investor.IsCorporate
                        ? investor.CorporateTaxId
                        : investor.Nationality == "Thailand"
                        ? investor.ThailandIdCard?.Front?.IdNumber
                        : investor.Passport?.PassportNumber,
                    VoidedReason = null,
                    EmailAddress = emailAddress
                });
            }

            return true;
        }
    }
}
