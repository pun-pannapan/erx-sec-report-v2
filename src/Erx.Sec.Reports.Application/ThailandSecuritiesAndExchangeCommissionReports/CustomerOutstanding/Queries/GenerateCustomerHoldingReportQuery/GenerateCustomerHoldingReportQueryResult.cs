using Erx.Sec.Reports.Domain.Models.Exchange;
using System.Collections.Generic;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GenerateCustomerHoldingReportQuery
{
    public class GenerateCustomerHoldingReportQueryResult
    {
        public string Id { get; set; }
        public string DateTime { get; set; }
        public IEnumerable<Asset> Assets { get; set; }
    }
}
