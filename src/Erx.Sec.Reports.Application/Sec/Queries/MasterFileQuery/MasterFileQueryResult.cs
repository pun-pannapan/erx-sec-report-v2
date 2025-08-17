using System.IO;

namespace Erx.Sec.Reports.Application.Sec.Queries.MasterFileQuery
{
    public class MasterFileQueryResult
    {
        public Stream Stream { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
