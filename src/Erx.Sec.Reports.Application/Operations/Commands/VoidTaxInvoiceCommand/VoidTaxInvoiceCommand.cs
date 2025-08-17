using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Commands.VoidTaxInvoiceCommand
{
    public class VoidTaxInvoiceCommand : IRequest<VoidTaxInvoiceCommandResult>
    {
        public string Id { get; set; }
        public string IssueDate { get; set; }
        public string InvestorId { get; set; }
        public string VoidedReason { get; set; }
    }

    internal class VoidTaxInvoiceCommandHandler : IRequestHandler<VoidTaxInvoiceCommand, VoidTaxInvoiceCommandResult>
    {
        private readonly IExchangeRepository<InvestorTaxInvoice> _taxInvoiceRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public VoidTaxInvoiceCommandHandler(IExchangeRepository<InvestorTaxInvoice> taxInvoiceRepository, IDateTimeProvider dateTimeProvider)
        {
            _taxInvoiceRepository = taxInvoiceRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<VoidTaxInvoiceCommandResult> Handle(VoidTaxInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _taxInvoiceRepository.GetEntityByIdAsync(request.Id, request.IssueDate);
            if (invoice is null || invoice.IsVoided)
            {
                return default;
            }

            invoice.IsVoided = true;
            invoice.LastModifiedDateTime = _dateTimeProvider.UtcNow;
            invoice.VoidedReason = request.VoidedReason;
            await _taxInvoiceRepository.UpdateEntityAsync(invoice);
            return new VoidTaxInvoiceCommandResult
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
