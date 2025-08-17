namespace Erx.Sec.Reports.Domain.DataTransferObjects
{
    public interface IPaginationRequest
    {
        int Page { get; set; }
        int PageSize { get; set; }
        string FromDateTime { get; set; }
        string ToDateTime { get; set; }
    }
}
