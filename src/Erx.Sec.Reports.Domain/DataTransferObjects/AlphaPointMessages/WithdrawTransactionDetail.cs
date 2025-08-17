using System;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class WithdrawTransactionDetail
    {
        public string TxId { get; set; }
        public string ExternalAddress { get; set; }
        public decimal Amount { get; set; }
        public bool Confirmed { get; set; }
        public DateTime? LastUpdated { get; set; }
        public DateTime? TimeSubmitted { get; set; }
        public string AccountProviderName { get; set; }
        public int AccountProviderId { get; set; }
    }
}
