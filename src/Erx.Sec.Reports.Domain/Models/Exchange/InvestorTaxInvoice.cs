using Erx.Sec.Reports.Domain.Attributes;
using Erx.Sec.Reports.Domain.Models.MySql;
using System;
using System.Collections.Generic;

namespace Erx.Sec.Reports.Domain.Models.Exchange
{
    [ContainerName("investor-tax-invoice")]
    public class InvestorTaxInvoice : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string IssueDate { get; set; }
        public string InvestorId { get; set; }
        public string EmailAddress { get; set; }

        public string FullName { get; set; }
        public string Address { get; set; }
        public string TaxId { get; set; }
        public string PreviousTaxInvoiceId { get; set; }
        public bool IsReissued { get; set; }

        public DateTime IssuedDateTime { get; set; }
        public DateTime LastModifiedDateTime { get; set; }
        public bool IsDownloaded { get; set; }
        public bool IsVoided { get; set; }
        public string VoidedReason { get; set; }
        public decimal TotalFee { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalBuyAmount { get; set; }
        public decimal TotalSellAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalNetAmount { get; set; }
        public string TotalNetAmountWordTh { get; set; }
        public string TotalNetAmountWordEn { get; set; }
        public List<TaxInvoice> TaxInvoices { get; set; }
        public List<WithdrawTaxInvoice> WithdrawTaxInvoice { get; set; }
        public decimal TotalWithholdingTax { get; set; }
        public decimal TotalNetAmountAfterTax { get; set; }
        public string TotalNetAmountAfterTaxWordTh { get; set; }
        public string TotalNetAmountAfterTaxWordEn { get; set; }
        public bool IsCorporate { get; set; }
        public bool IsWithholdingTaxRequired { get; set; }
    }
}
