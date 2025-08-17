using Erx.Sec.Reports.Application.DataTransferObjects;
using System.Collections.Generic;

namespace Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryQuery
{
    public class WithdrawHistoryQueryResult
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public List<WithdrawTransaction> Data { get; set; }
    }
}
