using System;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;

namespace Erx.Sec.Reports.Domain.Models.MySql
{
    public class Order
    {
        public int AccountId { get; set; }
        public int OrderId { get; set; }
        public Side Side { get; set; }
        public DateTime ReceiveDateTime { get; set; }
        public DateTime TimeStamp { get; set; }
        public DateTime LastUpdatedDateTime { get; set; }
    }
}
