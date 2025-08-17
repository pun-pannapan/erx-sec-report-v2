using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Queries.DownloadWithdrawTaxInvoiceQuery
{
    public class DownloadWithdrawTaxInvoiceQuery : IRequest<DownloadWithdrawTaxInvoiceQueryResult>
    {
        public string DocumentNo { get; set; }
        public string IssueDate { get; set; }
        public bool IsPrinted { get; set; }
    }

    internal class DownloadWithdrawTaxInvoiceQueryHandler : IRequestHandler<DownloadWithdrawTaxInvoiceQuery, DownloadWithdrawTaxInvoiceQueryResult>
    {
        private readonly IExchangeRepository<InvestorTaxInvoice> _repository;
        private readonly IPdfConverter _pdfConverter;
        private readonly IConfiguration _configuration;

        public DownloadWithdrawTaxInvoiceQueryHandler(
            IExchangeRepository<InvestorTaxInvoice> repository,
            IPdfConverter pdfConverter,
            IConfiguration configuration)
        {
            _repository = repository;
            _pdfConverter = pdfConverter;
            _configuration = configuration;
        }

        public async Task<DownloadWithdrawTaxInvoiceQueryResult> Handle(DownloadWithdrawTaxInvoiceQuery request, CancellationToken cancellationToken)
        {
            var report = await _repository.GetEntityByIdAsync(request.DocumentNo, request.IssueDate);
            if (report is null) return default;

            var data = new
            {
                isOriginal = report.IsVoided ? string.Empty : report.IsDownloaded ? "สำเนา/Copy" : "ต้นฉบับ/Original",
                isVoided = report.IsVoided ? "ยกเลิก/Voided" : string.Empty,
                investorId = report.InvestorId,
                fullName = report.FullName,
                address = report.Address,
                investorTaxId = report.TaxId,
                documentNo = report.Id,
                issueDate = report.IssueDate,
                records = report.WithdrawTaxInvoice.Select(e => new
                {
                    description = e.Description,
                    quantity = e.Quantity,
                    amount = e.Amount.ToString("N"),
                    price = e.Price.ToString("N"),
                    vatAmount = e.VatAmount.ToString("N"),
                    netAmount = e.NetAmount.ToString("N")
                }),
                totalAmount = report.TotalAmount.ToString("N"),
                totalVat = report.TotalVat.ToString("N"),
                totalNetAmount = report.TotalNetAmount.ToString("N"),
                totalNetAmountWordEn = report.TotalNetAmountWordEn,
                totalNetAmountWordTh = report.TotalNetAmountWordTh,
                replaceRemark = string.IsNullOrWhiteSpace(report.PreviousTaxInvoiceId)
                    ? null
                    : new[]
                    {
                        new { previousTaxInvoiceId = report.PreviousTaxInvoiceId }
                    }
            };

            await using var pdf = await _pdfConverter.GetPdfStreamAsync(_configuration["ReportTemplates:WithdrawTaxInvoice"], data);
            await using var bytes = new MemoryStream();
            await pdf.CopyToAsync(bytes, cancellationToken);

            if (!report.IsDownloaded && request.IsPrinted)
            {
                report.IsDownloaded = request.IsPrinted;
                await _repository.UpdateEntityAsync(report);
            }

            return new DownloadWithdrawTaxInvoiceQueryResult
            {
                Bytes = bytes.ToArray(),
                ContentType = "application/pdf",
                FileName = $"{report.Id}.pdf"
            };
        }
    }
}
