using System.IO;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IPdfConverter
    {
        Task<Stream> GetPdfStreamAsync(string templateUrl, object data, string password = default, string headerUrl = default);
    }
}
