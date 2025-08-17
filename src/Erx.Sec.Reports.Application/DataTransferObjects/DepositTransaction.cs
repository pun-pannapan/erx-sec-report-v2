using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using System;

namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class DepositTransaction
    {
        public string Asset { get; set; }
        [Format("yyyy-MM-dd HH:mm:ss")]
        public DateTime DateTime { get; set; }
        public string RequestCode { get; set; }
        public string Reference { get; set; }
        public decimal Amount { get; set; }
        public string AmountUnit { get; set; }
        public DepositTicketStatus Status { get; set; }
        public string SourceWalletAddress { get; set; }
    }
}
