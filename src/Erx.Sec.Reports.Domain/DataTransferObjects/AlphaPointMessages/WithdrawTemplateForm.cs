namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class WithdrawTemplateForm
    {
        public string TemplateType { get; set; }
        public string ExternalAddress { get; set; }
        public decimal Amount { get; set; }
    }
}
