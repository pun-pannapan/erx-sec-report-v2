namespace Erx.Sec.Reports.Application.Operations.Commands.DecryptFileCommand
{
    public class DecryptFileCommandResult
    {
        public byte[] Bytes { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
