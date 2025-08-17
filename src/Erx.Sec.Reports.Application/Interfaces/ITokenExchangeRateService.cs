using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface ITokenExchangeRateService
    {
        Task<List<DailyExchangeRate>> GetExchangeRateAgainstUsdAsync(DateTime datetime, params string[] tokens);
    }
}
