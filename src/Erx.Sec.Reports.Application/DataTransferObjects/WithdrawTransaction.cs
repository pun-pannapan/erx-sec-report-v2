using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using System;

namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class WithdrawTransaction
    {
        public string Asset { get; set; }
        [Format("yyyy-MM-dd HH:mm:ss")]
        public DateTime DateTime { get; set; }
        public string RequestCode { get; set; }
        public string Reference { get; set; }
        public decimal TotalAmount { get; set; }
        public string TotalAmountUnit { get; set; }
        public WithdrawTicketStatus Status { get; set; }
        public decimal Fee { get; set; }
        public string FeeUnit { get; set; }
        public decimal? FeeThaiBaht { get; set; }
        public string ToAddress { get; set; }
    }
}
