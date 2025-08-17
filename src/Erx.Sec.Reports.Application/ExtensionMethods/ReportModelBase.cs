using Erx.Sec.Reports.Domain.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Erx.Sec.Reports.Application.ExtensionMethods
{
    public static class ReportModelBase
    {
        public static bool IsUpdateRequired<TEntity>(this TEntity current, TEntity previous)
        {
            if (previous is null)
            {
                return true;
            }
            var result = false;
            var previousProperties = previous.GetType()
                .GetProperties()
                .Where(e => !Attribute.IsDefined(e, typeof(ExcludeIsUpdateRequired)))
                .ToList();
            var currentProperties = current.GetType()
                .GetProperties()
                .Where(e => !Attribute.IsDefined(e, typeof(ExcludeIsUpdateRequired)))
                .ToList();
            for (var i = 0; i < previousProperties.Count; i++)
            {
                var previousValue = previousProperties[i].GetValue(previous);
                var currentValue = currentProperties[i].GetValue(current);
                switch (previousValue)
                {
                    case null when currentValue is not null:
                    case string s when currentValue is not null && !previousValue.Equals(currentValue.ToString()):
                    case bool b when !previousValue.Equals(currentValue):
                    case int j when !previousValue.Equals(currentValue):
                    case decimal d when !previousValue.Equals(currentValue):
                    case DateTime dt when !previousValue.Equals(currentValue):
                        result = true;
                        break;
                    case IEnumerable<string> ss:
                        var f = ss.ToList();
                        var t = ((IEnumerable<string>)currentValue)?.ToList();
                        if (t is null || f.Count != t.Count || f.Any(t1 => t.Any(e => e != t1)))
                        {
                            result = true;
                        }
                        break;
                }

                if (result) break;
            }

            return result;
        }
    }
}
