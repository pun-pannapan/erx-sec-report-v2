namespace Erx.Sec.Reports.Application.DataTransferObjects
{
    public class CsvExportWithChecksumResponse
    {
        public byte[] Contents { get; set; }
        public string Checksum { get; set; }
    }
}
