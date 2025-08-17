using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Operations.Queries.TaxInvoiceQuery
{
    public class TaxInvoiceQuery : IRequest<List<TaxInvoiceQueryResult>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string EmailAddress { get; set; }
    }

    internal class TaxInvoiceQueryHandler : IRequestHandler<TaxInvoiceQuery, List<TaxInvoiceQueryResult>>
    {
        private readonly IExchangeRepository<InvestorTaxInvoice> _taxInvoiceRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public TaxInvoiceQueryHandler(IExchangeRepository<InvestorTaxInvoice> taxInvoiceRepository, IDateTimeProvider dateTimeProvider)
        {
            _taxInvoiceRepository = taxInvoiceRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<TaxInvoiceQueryResult>> Handle(TaxInvoiceQuery request, CancellationToken cancellationToken)
        {
            Func<IOrderedQueryable<InvestorTaxInvoice>, IQueryable<InvestorTaxInvoice>> predicate = e =>
            {
                var fromDate = _dateTimeProvider.Parse(request.FromDate);
                var toDate = (string.IsNullOrWhiteSpace(request.ToDate)
                    ? fromDate.AddDays(31)
                    : _dateTimeProvider.Parse(request.ToDate)).AddDays(1);
                var query = e.Where(f => f.IssuedDateTime >= fromDate && f.IssuedDateTime < toDate);

                if (!string.IsNullOrWhiteSpace(request.EmailAddress))
                {
                    query = query.Where(f => f.EmailAddress == request.EmailAddress);
                }

                return query;
            };

            var query = await _taxInvoiceRepository.QueryDefinitionAsync(predicate, cancellationToken);
            var results = query.Select(e => new TaxInvoiceQueryResult
            {
                DocumentNo = e.Id,
                IssueDate = e.IssueDate,
                InvestorId = e.InvestorId,
                FullName = e.FullName,
                EmailAddress = e.EmailAddress,
                IssueDateTime = e.IssuedDateTime,
                TaxId = e.TaxId,
                TotalFee = e.TotalFee,
                TotalVat = e.TotalVat,
                TotalAmount = e.TotalFee + e.TotalVat,
                IsOriginal = !e.IsDownloaded,
                IsReissued = e.IsReissued,
                IsVoided = e.IsVoided,
                VoidedReason = e.VoidedReason,
                PreviousTaxInvoice = e.PreviousTaxInvoiceId,
                TotalWithholdingTax = e.TotalWithholdingTax,
                TotalNetAmountAfterTax = e.TotalNetAmountAfterTax,
                IsCorporate = e.IsCorporate
            }).OrderByDescending(e => e.DocumentNo).ToList();

            return results;
        }
    }
}
