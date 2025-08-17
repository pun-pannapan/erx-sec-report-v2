using System.Collections.Generic;
using System.IO;

namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class UploadFileRequest
    {
        public string Filename { get; set; }
        public Stream Content { get; set; }
        public Dictionary<string, string> MetaData { get; set; } = new Dictionary<string, string>();
    }
}
