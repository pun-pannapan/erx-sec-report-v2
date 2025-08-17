namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class DepositInfo
    {
        public string AccountProviderName { get; set; }
        public string TXId { get; set; }
        public string FromAddress { get; set; }
        public string ToAddress { get; set; }
    }
}
