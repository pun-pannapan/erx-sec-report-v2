using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;

namespace Erx.Sec.Reports.Domain.Models.MySql
{
    public class DepositTransaction
    {
        public int DepositTicketId { get; set; }
        public int AccountId { get; set; }
        public int ProductId { get; set; }
        public decimal Amount { get; set; }
        public decimal FeeAmount { get; set; }
        public string RequestCode { get; set; }
        public long Tick { get; set; }
        public DepositInfo DepositInfo { get; set; }
    }
}
