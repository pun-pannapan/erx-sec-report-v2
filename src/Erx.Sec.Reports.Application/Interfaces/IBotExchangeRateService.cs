using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IBotExchangeRateService
    {
        Task<List<DailyExchangeRate>> GetUsdExchangeRateAgainstThaiBahtAsync(DateTime datetime);
        Task<List<DailyExchangeRate>> GetExchangeRateAgainstThaiBahtAsync(DateTime datetime, params string[] currencies);
    }
}
