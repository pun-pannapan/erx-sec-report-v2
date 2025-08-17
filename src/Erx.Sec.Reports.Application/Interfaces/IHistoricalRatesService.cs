using Erx.Sec.Reports.Domain.DataTransferObjects.ExchangeRate;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IHistoricalRatesService
    {
        Task<List<HistoricalRate>> GetHistoricalRates(string token, DateTime from, DateTime to);
    }
}
