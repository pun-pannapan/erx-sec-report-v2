namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class TradeDataObject
    {
        public int DMLType { get; set; }
        public string MessageType { get; set; }
        public int Position { get; set; }
        public string Object { get; set; }
    }
}
