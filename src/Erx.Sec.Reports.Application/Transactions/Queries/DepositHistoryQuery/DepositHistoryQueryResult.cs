using Erx.Sec.Reports.Application.DataTransferObjects;
using System.Collections.Generic;

namespace Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryQuery
{
    public class DepositHistoryQueryResult
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public List<DepositTransaction> Data { get; set; }
    }
}
