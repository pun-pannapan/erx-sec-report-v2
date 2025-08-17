using Erx.Sec.Reports.Domain.Attributes;

namespace Erx.Sec.Reports.Domain.Models.Exchange
{
    [ContainerName("investors")]
    public class Investor : ERX.Axis.Data.Entities.Investor, IBaseModel
    {
        public new string Id { get; set; }
    }
}
