using CsvHelper;
using CsvHelper.Configuration;
using Erx.Sec.Reports.Application.Interfaces;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class CsvService : ICsvService
    {
        public async Task<byte[]> CreateCsvAsync<T>(string delimiter, IEnumerable<T> records, CancellationToken cancellationToken)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = delimiter,
                Encoding = Encoding.UTF8,
                IgnoreReferences = true
            };
            await using var memoryStream = new MemoryStream();
            await using var stream = new StreamWriter(memoryStream);
            await using var csvWriter = new CsvWriter(stream, config);
            await csvWriter.WriteRecordsAsync(records, cancellationToken);
            await csvWriter.FlushAsync();
            await stream.FlushAsync();
            return memoryStream.ToArray();
        }
    }
}
