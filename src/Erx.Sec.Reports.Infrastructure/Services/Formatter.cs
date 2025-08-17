using Erx.Sec.Reports.Application.Interfaces;
using System.Globalization;

namespace Erx.Sec.Reports.Infrastructure.Services
{
    internal class Formatter : IFormatter
    {
        private const string DecimalFormat = "0,0.########################################";

        public decimal Decimal(string number)
        {
            return decimal.TryParse(number, out var dec) ? Decimal(dec) : 0;
        }

        public decimal Decimal(decimal number)
        {
            return decimal.Parse(number.ToString(DecimalFormat, CultureInfo.InvariantCulture));
        }
    }
}
