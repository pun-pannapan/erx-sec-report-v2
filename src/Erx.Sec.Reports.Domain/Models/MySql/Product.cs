using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;

namespace Erx.Sec.Reports.Domain.Models.MySql
{
    public class Product
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Symbol { get; set; }
        public ProductType ProductType { get; set; }
        public decimal TickSize { get; set; }
        public bool IsDisabled { get; set; }
        public int DecimalPlaces { get; set; }
    }
}
