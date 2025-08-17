using Erx.Sec.Reports.Application.Interfaces;
using System;
using System.Globalization;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class DateTimeProvider : IDateTimeProvider
    {
        private readonly string[] _dateTimeFormat = { "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd", "yyyyMMdd", "yyyy-MM" };
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime ThaiTime => UtcNow.AddHours(7);
        public DateTime ConvertTimestampToUtcDateTime(long ticks) => new(ticks, DateTimeKind.Utc);
        public DateTime ConvertTimestampToThaiDateTime(long ticks) => new DateTime(ticks).AddHours(7);

        public DateTime Parse(string datetime)
        {
            var result =
                DateTime.TryParseExact(datetime, _dateTimeFormat, null, DateTimeStyles.None, out var dt)
                    ? dt
                    : default;

            return result;
        }

        public bool TryParse(string datetime, out DateTime dt)
        {
            if (string.IsNullOrWhiteSpace(datetime) || !DateTime.TryParseExact(datetime, _dateTimeFormat, null, DateTimeStyles.None, out var d))
            {
                dt = default;
                return false;
            }

            dt = d;
            return true;
        }

        public long ConvertToEpochTimestamp(DateTime datetime)
        {
            var t = datetime - new DateTime(1970, 1, 1);
            return (long)t.TotalSeconds;
        }
    }
}
