namespace Erx.Sec.Reports.Application.Sec.Queries.GetFailedLogQuery
{
    public class GetFailedLogQueryResult
    {
        public int Row { get; set; }
        public string Column { get; set; }
        public string ErrorValue { get; set; }
        public string ErrorMessage { get; set; }
    }
}
