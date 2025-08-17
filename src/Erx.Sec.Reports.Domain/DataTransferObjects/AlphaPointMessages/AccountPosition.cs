using System.Collections.Generic;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class AccountPosition
    {
        public int AccountId { get; set; }
        public List<Position> Positions { get; set; }
    }
}
