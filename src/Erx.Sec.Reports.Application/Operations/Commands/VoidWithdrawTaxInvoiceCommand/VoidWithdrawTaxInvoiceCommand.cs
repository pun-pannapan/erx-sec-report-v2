using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.VoidWithdrawTaxInvoiceCommand
{
    public class VoidWithdrawTaxInvoiceCommand : IRequest<VoidWithdrawTaxInvoiceCommandResult>
    {
        public string Id { get; set; }
        public string IssueDate { get; set; }
        public string InvestorId { get; set; }
        public string VoidedReason { get; set; }
    }

    internal class VoidWithdrawTaxInvoiceCommandHandler : IRequestHandler<VoidWithdrawTaxInvoiceCommand, VoidWithdrawTaxInvoiceCommandResult>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExchangeRepository<InvestorTaxInvoice> _repository;

        public VoidWithdrawTaxInvoiceCommandHandler(
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<InvestorTaxInvoice> repository)
        {
            _dateTimeProvider = dateTimeProvider;
            _repository = repository;
        }

        public async Task<VoidWithdrawTaxInvoiceCommandResult> Handle(VoidWithdrawTaxInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _repository.GetEntityByIdAsync(request.Id, request.IssueDate);
            if (invoice is null || invoice.IsVoided)
            {
                return default;
            }

            invoice.IsVoided = true;
            invoice.LastModifiedDateTime = _dateTimeProvider.UtcNow;
            invoice.VoidedReason = request.VoidedReason;
            await _repository.UpdateEntityAsync(invoice);
            return new VoidWithdrawTaxInvoiceCommandResult
            {
                DocumentNo = invoice.Id,
                IssueDate = invoice.IssueDate,
                InvestorId = invoice.InvestorId,
                FullName = invoice.FullName,
                EmailAddress = invoice.EmailAddress,
                IssueDateTime = invoice.IssuedDateTime,
                TaxId = invoice.TaxId,
                TotalFee = invoice.TotalAmount,
                TotalVat = invoice.TotalVat,
                TotalAmount = invoice.TotalNetAmount,
                IsOriginal = !invoice.IsDownloaded,
                IsReissued = invoice.IsReissued,
                IsVoided = invoice.IsVoided,
                VoidedReason = invoice.VoidedReason
            };
        }
    }
}
