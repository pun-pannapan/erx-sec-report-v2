using Erx.Sec.Reports.Application.DataTransferObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IReportService
    {
        Task<IEnumerable<TResult>> TransformAsync<TInput, TResult>(IEnumerable<TInput> records);
        Task<byte[]> TransformAsync<TInput>(IEnumerable<TInput> records);
        Task<CsvExportWithChecksumResponse> CsvExportWithChecksumAsync<TInput>(IEnumerable<TInput> records);
    }
}
