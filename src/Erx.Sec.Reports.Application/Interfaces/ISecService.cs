using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ISecService
    {
        Task<byte[]> EncryptAsync(DateTime date, Stream stream, bool isMonthly);
        Task<byte[]> DecryptAsync(DateTime date, Stream stream, bool isMonthly);
        Task UploadFileAsync(string fileName, byte[] bytes);
        Task<SecTemplateFile> GetTemplateFile(TemplateFile file);
        Task<SecTemplateFile> GetMasterFile(MasterFile file);
        Task<List<SecUploadStatus>> GetStatus(int page);
        Task<SecFailLog> GetFailedLog(string id);
    }
}
