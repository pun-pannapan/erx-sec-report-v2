using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models.Exchange;
using GreatFriends.ThaiBahtText;
using MediatR;
using NumericWordsConversion;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.ReIssueTaxInvoiceCommand
{
    public class ReIssueTaxInvoiceCommand : IRequest<ReIssueTaxInvoiceCommandResult>
    {
        public string DateTime { get; set; }
        public string InvestorId { get; set; }
    }

    internal class ReIssueTaxInvoiceCommandHandler : IRequestHandler<ReIssueTaxInvoiceCommand, ReIssueTaxInvoiceCommandResult>
    {
        private readonly IMediator _mediator;
        private readonly IMySqlRepository _repository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorTaxInvoice> _taxInvoiceRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public ReIssueTaxInvoiceCommandHandler(
            IMediator mediator,
            IMySqlRepository repository,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<InvestorTaxInvoice> taxInvoiceRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _mediator = mediator;
            _repository = repository;
            _investorRepository = investorRepository;
            _taxInvoiceRepository = taxInvoiceRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<ReIssueTaxInvoiceCommandResult> Handle(ReIssueTaxInvoiceCommand request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            if (investor is null) throw new Exception("Investor not found");
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var fromDateTimeUtc = datetime.AddHours(-7);
            var toDateTimeUtc = fromDateTimeUtc.AddDays(1);
            var issueDate = datetime.ToString("yyyy-MM-dd");
            var prefix = $"RT-{datetime:yyyyMM}";
            var currentInvoices = await _taxInvoiceRepository.QueryDefinitionAsync(e =>
                    e.Where(f => f.IssueDate == issueDate
                                 && f.Id.StartsWith(prefix)
                                 && f.InvestorId == request.InvestorId), cancellationToken);
            var latestTaxInvoice = currentInvoices.OrderByDescending(e => e.LastModifiedDateTime).ToList().FirstOrDefault();
            if (latestTaxInvoice is null || !latestTaxInvoice.IsVoided || latestTaxInvoice.IsReissued)
                throw new Exception("Previous tax invoice not found or is not voided");

            var records = await _repository.GetTradingFeeTaxInvoiceAsync(fromDateTimeUtc, toDateTimeUtc, 0);
            var recordGroups = records.GroupBy(e => e.AccountId).ToList();
            var accountIds = await _repository.GetAccountIdsDictionaryAsync();

            if (!accountIds.TryGetValue(investor.OktaId, out var accountId)) return default;
            var transactions = recordGroups.FirstOrDefault(e => e.Key == accountId)?.ToList();
            if (transactions is null) return default;

            var sequenceNumber = await _mediator.Send(new SequenceNumberCommand.SequenceNumberCommand
            {
                Prefix = prefix,
                SequenceNumberType = SequenceNumberType.TaxInvoice
            }, cancellationToken);

            var totalBuy = transactions.Where(e => e.Side == Side.Buy).Sum(e => e.NetAmount);
            var totalSell = transactions.Where(e => e.Side == Side.Sell).Sum(e => e.NetAmount);
            var totalNetAmount = totalSell - totalBuy;

            var totalFee = transactions.Sum(e => e.FeeExcludeVat);
            var isWithholdingTaxRequired = latestTaxInvoice.IsWithholdingTaxRequired;
            var withHoldingTax = isWithholdingTaxRequired ? (totalFee * 3) / 100 : 0m;
            var totalNetAmountAfterTax = Math.Abs(totalNetAmount) - withHoldingTax;

            var emailAddress = investor.EmailAddresses?.FirstOrDefault(e => e.IsPrimary)?.Address
                               ?? investor.EmailAddresses?.FirstOrDefault()?.Address;
            var invoice = new InvestorTaxInvoice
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
                Address = investor.OtherAddress?.FormattedAddress,
                IsCorporate = investor.IsCorporate,
                IsWithholdingTaxRequired = isWithholdingTaxRequired,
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
                EmailAddress = emailAddress,
                PreviousTaxInvoiceId = latestTaxInvoice.Id
            };
            await _taxInvoiceRepository.CreateEntityAsync(invoice);

            latestTaxInvoice.IsReissued = true;
            await _taxInvoiceRepository.UpdateEntityAsync(latestTaxInvoice);

            return new ReIssueTaxInvoiceCommandResult
            {
                DocumentNo = invoice.Id,
                IssueDate = invoice.IssueDate,
                InvestorId = invoice.InvestorId,
                FullName = invoice.FullName,
                EmailAddress = invoice.EmailAddress,
                IssueDateTime = invoice.IssuedDateTime,
                TaxId = invoice.TaxId,
                TotalFee = invoice.TotalFee,
                TotalVat = invoice.TotalVat,
                TotalAmount = invoice.TotalFee + invoice.TotalVat,
                IsOriginal = !invoice.IsDownloaded,
                IsReissued = invoice.IsReissued,
                IsVoided = invoice.IsVoided,
                VoidedReason = invoice.VoidedReason
            };
        }
    }
}
