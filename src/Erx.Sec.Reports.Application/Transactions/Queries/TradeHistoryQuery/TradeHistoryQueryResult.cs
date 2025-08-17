using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Domain.DataTransferObjects;
using System.Collections.Generic;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryQuery
{
    public class TradeHistoryQueryResult : IPaginationResponse<TradeTransaction>
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public List<TradeTransaction> Data { get; set; }
    }
}
