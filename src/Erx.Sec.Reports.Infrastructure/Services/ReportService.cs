using CsvHelper;
using CsvHelper.Configuration;
using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class ReportService : IReportService
    {
        public async Task<IEnumerable<TResult>> TransformAsync<TInput, TResult>(IEnumerable<TInput> records)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                Encoding = Encoding.UTF8,
                IgnoreReferences = true,
                HasHeaderRecord = false
            };
            await using var memoryStream = new MemoryStream();
            await using var stream = new StreamWriter(memoryStream);
            await using var csvWriter = new CsvWriter(stream, config);
            await csvWriter.WriteRecordsAsync(records);
            await csvWriter.FlushAsync().ConfigureAwait(false);
            await stream.FlushAsync().ConfigureAwait(false);

            memoryStream.Position = 0;
            using var reader = new StreamReader(memoryStream);
            using var csv = new CsvReader(reader, config);
            var results = csv.GetRecords<TResult>().ToList();
            return results;
        }

        public async Task<byte[]> TransformAsync<TInput>(IEnumerable<TInput> records)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                Encoding = Encoding.UTF8,
                IgnoreReferences = true
            };

            await using var memoryStream = new MemoryStream();
            await using var stream = new StreamWriter(memoryStream);
            await using var csvWriter = new CsvWriter(stream, config);
            await csvWriter.WriteRecordsAsync(records);
            await csvWriter.FlushAsync().ConfigureAwait(false);
            await stream.FlushAsync().ConfigureAwait(false);

            memoryStream.Position = 0;
            var bytes = memoryStream.ToArray();
            return bytes;
        }

        public async Task<CsvExportWithChecksumResponse> CsvExportWithChecksumAsync<TInput>(IEnumerable<TInput> records)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                Encoding = Encoding.UTF8,
                IgnoreReferences = true
            };

            await using var memoryStream = new MemoryStream();
            await using var stream = new StreamWriter(memoryStream);
            await using var csvWriter = new CsvWriter(stream, config);
            await csvWriter.WriteRecordsAsync(records);
            await csvWriter.FlushAsync().ConfigureAwait(false);
            await stream.FlushAsync().ConfigureAwait(false);

            memoryStream.Position = 0;
            var bytes = memoryStream.ToArray();
            using var md5 = MD5.Create();
            var hash = md5.ComputeHash(bytes);
            var checksum = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            return new CsvExportWithChecksumResponse
            {
                Contents = bytes,
                Checksum = checksum
            };
        }
    }
}
