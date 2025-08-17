using System.IO;

namespace Erx.Sec.Reports.Application.Sec.Commands.EncryptCommand
{
    public class EncryptCommandResult
    {
        public Stream Stream { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
