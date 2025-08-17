namespace Erx.Sec.Reports.Domain.Models.MySql
{
    public class Instrument
    {
        public int InstrumentId { get; set; }
        public string Symbol { get; set; }
        public int Product1Id { get; set; }
        public string Product1Symbol { get; set; }
        public int Product2Id { get; set; }
        public string Product2Symbol { get; set; }
        public bool IsDisabled { get; set; }
    }
}
