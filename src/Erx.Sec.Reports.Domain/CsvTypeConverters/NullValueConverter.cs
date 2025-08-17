using System;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Erx.Sec.Reports.Domain.CsvTypeConverters
{
    public class NullValueConverter : ITypeConverter
    {
        public string ConvertToString(object value, IWriterRow row, MemberMapData memberMapData)
        {
            if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
                return "-";

            var format = memberMapData.TypeConverterOptions.Formats is null ? string.Empty : memberMapData.TypeConverterOptions.Formats.FirstOrDefault();
            if (format is null || string.IsNullOrWhiteSpace(format)) return value.ToString();

            value = value switch
            {
                decimal _ when decimal.TryParse(value.ToString(), out var v) => v.ToString(format),
                DateTime _ when DateTime.TryParse(value.ToString(), out var v) => v.ToString(format),
                _ => value
            };

            return value.ToString();
        }

        public object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
        {
            throw new NotImplementedException();
        }
    }
}
