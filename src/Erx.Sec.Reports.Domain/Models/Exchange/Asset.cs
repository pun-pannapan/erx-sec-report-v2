namespace Erx.Sec.Reports.Domain.Models.Exchange
{
    public class Asset
    {
        public int ProductId { get; set; }
        public string Symbol { get; set; }
        public int DecimalPlaces { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public decimal Balance { get; set; }
        public decimal ExchangeRate { get; set; }
    }
}
