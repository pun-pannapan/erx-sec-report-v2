using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Enums;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX.Axis.Data;
using GreatFriends.ThaiBahtText;
using MediatR;
using NumericWordsConversion;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.GenerateWithdrawTaxInvoiceCommand
{
    public class GenerateWithdrawTaxInvoiceCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class GenerateWithdrawTaxInvoiceCommandHandler : IRequestHandler<GenerateWithdrawTaxInvoiceCommand, bool>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorTaxInvoice> _invoiceRepository;
        private readonly IMediator _mediator;

        public GenerateWithdrawTaxInvoiceCommandHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<InvestorTaxInvoice> invoiceRepository,
            IMediator mediator)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _investorRepository = investorRepository;
            _mediator = mediator;
            _invoiceRepository = invoiceRepository;
        }

        public async Task<bool> Handle(GenerateWithdrawTaxInvoiceCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.Parse(request.DateTime);
            var fromDateTimeUtc = datetime.AddHours(-7);
            var toDateTimeUtc = fromDateTimeUtc.AddDays(1);
            var prefix = $"RW-{datetime:yyyyMM}";
            var currentDateInvoices = await _invoiceRepository.QueryDefinitionAsync(e => e.Where(f =>
                                                    f.IssueDate == request.DateTime
                                                    && f.Id.StartsWith(prefix)), cancellationToken);
            if (currentDateInvoices.Any())
                throw new Exception($"Withdraw tax invoices for {request.DateTime} already created");

            var accountIds = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var query = await _investorRepository.QueryDefinitionAsync(e => e.Where(f =>
                                     f.AccountOpenedDate != null &&
                                     f.AccountClosedDate == null &&
                                     f.RejectReason == null &&
                                     !f.IsRejectEmailSent), cancellationToken);
            var investors = query.Where(e => e.Approve2 == null || (e.Approve2 != null && e.Approve2.ApproveStatus != ApproveStatus.Rejected)).ToList();
            var records = await _mySqlRepository.GetDailyWithdrawTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);
            var recordGroups = records.GroupBy(e => e.AccountId).ToList();

            foreach (var investor in investors)
            {
                if (!accountIds.TryGetValue(investor.OktaId, out var accountId)) continue;
                var transactions = recordGroups.FirstOrDefault(e => e.Key == accountId)?.ToList();
                if (transactions is null) continue;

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
                await _invoiceRepository.CreateEntityAsync(new InvestorTaxInvoice
                {
                    Id = $"{prefix}{datetime:dd}-{sequenceNumber.ToString().PadLeft(5, '0')}",
                    IssueDate = datetime.ToString("yyyy-MM-dd"),
                    InvestorId = investor.Id,
                    IsDownloaded = false,
                    IssuedDateTime = datetime,
                    LastModifiedDateTime = _dateTimeProvider.UtcNow,
                    IsVoided = false,
                    TotalFee = withdrawTaxInvoices.Sum(e => e.Amount),
                    TotalAmount = withdrawTaxInvoices.Sum(e => e.Amount),
                    TotalVat = withdrawTaxInvoices.Sum(e => e.VatAmount),
                    TotalNetAmount = totalNetAmount,
                    TotalNetAmountWordEn = Math.Abs(totalNetAmount).ToCurrencyWords(),
                    TotalNetAmountWordTh = Math.Abs(totalNetAmount).ThaiBahtText(),
                    WithdrawTaxInvoice = withdrawTaxInvoices,
                    IsCorporate = investor.IsCorporate,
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
                                  ?? investor.EmailAddresses?.FirstOrDefault()?.Address
                });
            }

            return true;
        }
    }
}
