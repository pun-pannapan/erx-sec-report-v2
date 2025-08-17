using System.Collections.Generic;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class AllAccountPositions
    {
        public int OMSId { get; set; }
        public List<AccountPosition> AccountPositions { get; set; }
    }
}
