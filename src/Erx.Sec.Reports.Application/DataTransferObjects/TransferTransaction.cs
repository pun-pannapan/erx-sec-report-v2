using CsvHelper.Configuration.Attributes;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using System;

namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class TransferTransaction
    {
        public string Asset { get; set; }
        [Format("yyyy-MM-dd HH:mm:ss")]
        public DateTime DateTime { get; set; }
        public TransferType Type { get; set; }
        public int TransferId { get; set; }
        public decimal TotalAmount { get; set; }
        public string TotalAmountUnit { get; set; }
        public TransferState Status { get; set; }
        public string SenderReceiver { get; set; }
    }
}
