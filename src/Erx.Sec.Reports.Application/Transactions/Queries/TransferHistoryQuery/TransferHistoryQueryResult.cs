using Erx.Sec.Reports.Application.DataTransferObjects;
using System.Collections.Generic;

namespace Erx.Sec.Reports.Application.Transactions.Queries.TransferHistoryQuery
{
    public class TransferHistoryQueryResult
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public List<TransferTransaction> Data { get; set; }
    }
}
