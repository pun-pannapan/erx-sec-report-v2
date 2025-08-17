using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Application.PipelineBehaviors
{
    public abstract class OktaHttpContextRequest
    {
        [JsonIgnore]
        public string OktaId { get; set; }
        [JsonIgnore]
        public string InvestorId { get; set; }
    }
}
