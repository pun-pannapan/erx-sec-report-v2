using System.Collections.Generic;

namespace Erx.Sec.Reports.Domain.DataTransferObjects
{
    public interface IPaginationResponse<T>
    {
        int CurrentPage { get; set; }
        int TotalPages { get; set; }
        int TotalRecords { get; set; }
        List<T> Data { get; set; }
    }
}
