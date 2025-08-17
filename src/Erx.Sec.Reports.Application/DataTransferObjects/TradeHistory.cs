namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class TradeHistory
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int InstrumentId { get; set; }
        public string Side { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }
}
