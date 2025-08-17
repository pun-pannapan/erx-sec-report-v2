using System.IO;

namespace Erx.Sec.Reports.Application.Sec.Queries.TemplateFileQuery
{
    public class TemplateFileQueryResult
    {
        public Stream Stream { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
