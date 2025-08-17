using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Operations.Commands.ReIssueTaxInvoiceCommand;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using GreatFriends.ThaiBahtText;
using MediatR;
using NumericWordsConversion;
using System;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.ReIssueWithdrawTaxInvoiceCommand
{
    public class ReIssueWithdrawTaxInvoiceCommand : IRequest<ReIssueTaxInvoiceCommandResult>
    {
        public string DateTime { get; set; }
        public string InvestorId { get; set; }
        [JsonIgnore]
        public Investor Investor { get; set; }
    }

    internal class ReIssueWithdrawTaxInvoiceCommandHandler : IRequestHandler<ReIssueWithdrawTaxInvoiceCommand, ReIssueTaxInvoiceCommandResult>
    {
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IExchangeRepository<InvestorTaxInvoice> _repository;

        public ReIssueWithdrawTaxInvoiceCommandHandler(
            IMediator mediator,
            IDateTimeProvider dateTimeProvider,
            IMySqlRepository mySqlRepository,
            IExchangeRepository<InvestorTaxInvoice> repository)
        {
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
            _mySqlRepository = mySqlRepository;
            _repository = repository;
        }

        public async Task<ReIssueTaxInvoiceCommandResult> Handle(ReIssueWithdrawTaxInvoiceCommand request, CancellationToken cancellationToken)
        {
            var investor = request.Investor;
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var fromDateTimeUtc = datetime.AddHours(-7);
            var toDateTimeUtc = fromDateTimeUtc.AddDays(1);
            var issueDate = datetime.ToString("yyyy-MM-dd");
            var prefix = $"RW-{datetime:yyyyMM}";
            var currentInvoices = await _repository.QueryDefinitionAsync(e =>
                            e.Where(a => a.IssueDate == issueDate
                                         && a.Id.StartsWith(prefix)
                                         && a.InvestorId == request.InvestorId), cancellationToken);
            var latestTaxInvoice = currentInvoices.OrderByDescending(e => e.LastModifiedDateTime).ToList().FirstOrDefault();
            if (latestTaxInvoice is null || !latestTaxInvoice.IsVoided || latestTaxInvoice.IsReissued)
                throw new Exception("Previous tax invoice not found or is not voided");

            var records = await _mySqlRepository.GetDailyWithdrawTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);
            var recordGroups = records.GroupBy(e => e.AccountId).ToList();
            var accountIds = await _mySqlRepository.GetAccountIdsDictionaryAsync();

            if (!accountIds.TryGetValue(investor.OktaId, out var accountId)) return default;
            var transactions = recordGroups.FirstOrDefault(e => e.Key == accountId)?.ToList();
            if (transactions is null) return default;

            var sequenceNumber = await _mediator.Send(new SequenceNumberCommand.SequenceNumberCommand
            {
                Prefix = prefix,
                SequenceNumberType = SequenceNumberType.WithdrawTaxInvoice
            }, cancellationToken);

            var withdrawTaxInvoices = (from t in transactions
                                       let vatAmount = (t.FeeAmount / 107) * 7
                                       let requestCode = t.RequestCode[..8]
                                       select new WithdrawTaxInvoice
                                       {
                                           Description = $"Withdrawal fee ID# THBWD-{requestCode}",
                                           RequestCode = requestCode,
                                           Quantity = 1,
                                           Amount = t.FeeAmount - vatAmount,
                                           Price = t.FeeAmount - vatAmount,
                                           VatAmount = vatAmount,
                                           NetAmount = t.FeeAmount,
                                       }).ToList();
            var totalNetAmount = withdrawTaxInvoices.Sum(e => e.NetAmount);
            var reissuedInvoice = new InvestorTaxInvoice
            {
                Id = $"{prefix}{datetime:dd}-{sequenceNumber.ToString().PadLeft(5, '0')}",
                IssueDate = datetime.ToString("yyyy-MM-dd"),
                InvestorId = investor.Id,
                IsDownloaded = false,
                IssuedDateTime = datetime,
                LastModifiedDateTime = _dateTimeProvider.UtcNow,
                IsVoided = false,
                TotalAmount = withdrawTaxInvoices.Sum(e => e.Amount),
                TotalVat = withdrawTaxInvoices.Sum(e => e.VatAmount),
                TotalNetAmount = totalNetAmount,
                TotalNetAmountWordEn = Math.Abs(totalNetAmount).ToCurrencyWords(),
                TotalNetAmountWordTh = Math.Abs(totalNetAmount).ThaiBahtText(),
                WithdrawTaxInvoice = withdrawTaxInvoices,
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
                EmailAddress = investor.EmailAddresses?.FirstOrDefault(e => e.IsPrimary)?.Address
                               ?? investor.EmailAddresses?.FirstOrDefault()?.Address,
                PreviousTaxInvoiceId = latestTaxInvoice.Id
            };
            await _repository.CreateEntityAsync(reissuedInvoice);
            latestTaxInvoice.IsReissued = true;
            await _repository.UpdateEntityAsync(latestTaxInvoice);

            return new ReIssueTaxInvoiceCommandResult
            {
                DocumentNo = reissuedInvoice.Id,
                IssueDate = reissuedInvoice.IssueDate,
                InvestorId = reissuedInvoice.InvestorId,
                FullName = reissuedInvoice.FullName,
                EmailAddress = reissuedInvoice.EmailAddress,
                IssueDateTime = reissuedInvoice.IssuedDateTime,
                TaxId = reissuedInvoice.TaxId,
                TotalFee = reissuedInvoice.TotalAmount,
                TotalVat = reissuedInvoice.TotalVat,
                TotalAmount = reissuedInvoice.TotalNetAmount,
                IsOriginal = !reissuedInvoice.IsDownloaded,
                IsReissued = reissuedInvoice.IsReissued,
                IsVoided = reissuedInvoice.IsVoided,
                VoidedReason = reissuedInvoice.VoidedReason
            };
        }
    }
}
