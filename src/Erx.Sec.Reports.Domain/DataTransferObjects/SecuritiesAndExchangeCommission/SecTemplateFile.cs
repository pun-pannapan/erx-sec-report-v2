using System.IO;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class SecTemplateFile
    {
        public Stream Stream { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
