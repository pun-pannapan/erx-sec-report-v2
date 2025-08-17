namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class TradeHistoryDownload
    {
        public int InstrumentId { get; set; }
        public string Side { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
    }
}
