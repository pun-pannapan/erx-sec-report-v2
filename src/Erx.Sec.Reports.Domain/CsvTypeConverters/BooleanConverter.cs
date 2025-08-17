using System;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Erx.Sec.Reports.Domain.CsvTypeConverters
{
    public class BooleanConverter : ITypeConverter
    {
        public string ConvertToString(object value, IWriterRow row, MemberMapData memberMapData)
        {
            return value switch
            {
                null when memberMapData.Member.Name.Equals("customerwalletissmartwallet", StringComparison.InvariantCultureIgnoreCase) => "-",
                null => "F",
                _ => Convert.ToBoolean(value) ? "T" : "F"
            };
        }

        public object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData)
        {
            throw new NotImplementedException();
        }
    }
}
