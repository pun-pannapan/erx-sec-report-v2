using System;

namespace Erx.Sec.Reports.Application.Operations.Queries.TaxInvoiceQuery
{
    public class TaxInvoiceQueryResult
    {
        public string DocumentNo { get; set; }
        public string IssueDate { get; set; }
        public string InvestorId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime IssueDateTime { get; set; }
        public string TaxId { get; set; }
        public decimal TotalFee { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsOriginal { get; set; }
        public bool IsReissued { get; set; }
        public bool IsVoided { get; set; }
        public string VoidedReason { get; set; }
        public string PreviousTaxInvoice { get; set; }
        public decimal TotalWithholdingTax { get; set; }
        public decimal TotalNetAmountAfterTax { get; set; }
        public bool IsCorporate { get; set; }
    }
}
