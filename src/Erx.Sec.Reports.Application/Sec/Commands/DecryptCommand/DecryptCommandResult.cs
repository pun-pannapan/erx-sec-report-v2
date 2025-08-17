using System.IO;

namespace Erx.Sec.Reports.Application.Sec.Commands.DecryptCommand
{
    public class DecryptCommandResult
    {
        public Stream Stream { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
