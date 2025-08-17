using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Queries.DownloadTaxInvoiceQuery
{
    public class DownloadTaxInvoiceQuery : IRequest<DownloadTaxInvoiceQueryResult>
    {
        public string DocumentNo { get; set; }
        public string IssueDate { get; set; }
        public bool IsPrinted { get; set; }
    }

    internal class DownloadTaxInvoiceQueryHandler : IRequestHandler<DownloadTaxInvoiceQuery, DownloadTaxInvoiceQueryResult>
    {
        private readonly IExchangeRepository<InvestorTaxInvoice> _taxInvoiceRepository;
        private readonly IPdfConverter _pdfConverter;
        private readonly IConfiguration _configuration;

        public DownloadTaxInvoiceQueryHandler(IExchangeRepository<InvestorTaxInvoice> taxInvoiceRepository, IPdfConverter pdfConverter, IConfiguration configuration)
        {
            _taxInvoiceRepository = taxInvoiceRepository;
            _pdfConverter = pdfConverter;
            _configuration = configuration;
        }

        public async Task<DownloadTaxInvoiceQueryResult> Handle(DownloadTaxInvoiceQuery request, CancellationToken cancellationToken)
        {
            var report = await _taxInvoiceRepository.GetEntityByIdAsync(request.DocumentNo, request.IssueDate);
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
                records = report.TaxInvoices.Select(e => new
                {
                    token = e.Symbol,
                    side = e.Side.ToString(),
                    contract = e.ExecutionId,
                    quantity = e.Quantity,
                    price = e.Price.ToString("N"),
                    amount = e.Amount.ToString("N"),
                    fees = e.FeeExcludeVat.ToString("N"),
                    vat = e.FeeVat.ToString("N"),
                    net = e.Side == Side.Buy ? $"({e.NetAmount:N})" : $"{e.NetAmount:N}"
                }),
                totalFee = report.TotalFee.ToString("N"),
                totalVat = report.TotalVat.ToString("N"),
                totalBuyAmount = $"({report.TotalBuyAmount:N})",
                totalSellAmount = report.TotalSellAmount.ToString("N"),
                totalNetAmount = report.TotalNetAmount < 0
                    ? $"({Math.Abs(report.TotalNetAmount):N})"
                    : $"{report.TotalNetAmount:N}",
                totalNetAmountWordTh = report.IsWithholdingTaxRequired ? report.TotalNetAmountAfterTaxWordTh : report.TotalNetAmountWordTh,
                totalNetAmountWordEn = report.IsWithholdingTaxRequired ? report.TotalNetAmountAfterTaxWordEn : report.TotalNetAmountWordEn,
                replaceRemark = string.IsNullOrWhiteSpace(report.PreviousTaxInvoiceId)
                    ? null
                    : new[]
                    {
                        new { previousTaxInvoiceId = report.PreviousTaxInvoiceId }
                    },
                withholdingTax = report.IsWithholdingTaxRequired
                    ? new[]
                        {
                            new
                            {
                                totalWithholdingTax = report.TotalWithholdingTax.ToString("N"),
                                totalNetAmountAfterTax = report.TotalNetAmountAfterTax.ToString("N")
                            }
                        }
                    : null
            };
            await using var pdf = await _pdfConverter.GetPdfStreamAsync(_configuration["ReportTemplates:TaxInvoice"], data);
            await using var bytes = new MemoryStream();
            await pdf.CopyToAsync(bytes, cancellationToken);

            if (!report.IsDownloaded && request.IsPrinted)
            {
                report.IsDownloaded = request.IsPrinted;
                await _taxInvoiceRepository.UpdateEntityAsync(report);
            }

            return new DownloadTaxInvoiceQueryResult
            {
                Bytes = bytes.ToArray(),
                ContentType = "application/pdf",
                FileName = $"{report.Id}.pdf"
            };
        }
    }
}
