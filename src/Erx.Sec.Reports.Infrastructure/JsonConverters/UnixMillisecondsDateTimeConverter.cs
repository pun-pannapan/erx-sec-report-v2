using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Erx.Sec.Reports.Infrastructure.JsonConverters
{
    public class UnixMillisecondsDateTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateTime = DateTime.MinValue;
            switch (reader.TokenType)
            {
                case JsonTokenType.None:
                    break;
                case JsonTokenType.StartObject:
                    break;
                case JsonTokenType.EndObject:
                    break;
                case JsonTokenType.StartArray:
                    break;
                case JsonTokenType.EndArray:
                    break;
                case JsonTokenType.PropertyName:
                    break;
                case JsonTokenType.Comment:
                    break;
                case JsonTokenType.String:
                    var x = reader.GetString();
                    if (!string.IsNullOrWhiteSpace(x))
                        dateTime = DateTime.Parse(x, null, DateTimeStyles.AssumeUniversal);
                    break;
                case JsonTokenType.Number:
                    if (reader.TryGetInt64(out var intValue))
                    {
                        return new DateTime(1970, 1, 1).AddMilliseconds(intValue);
                    }
                    break;
                case JsonTokenType.True:
                    break;
                case JsonTokenType.False:
                    break;
                case JsonTokenType.Null:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return dateTime;
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}
