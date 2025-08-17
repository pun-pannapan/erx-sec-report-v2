using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.FiatExchangeRateQuery
{
    public class FiatExchangeRateQuery : IRequest<IEnumerable<FiatExchangeRateQueryResult>>
    {
        public DateTime DateTime { get; set; }
        public string[] Currencies { get; set; }
    }

    internal class FiatExchangeRateQueryHandler : IRequestHandler<FiatExchangeRateQuery, IEnumerable<FiatExchangeRateQueryResult>>
    {
        private readonly IBotExchangeRateService _botExchangeRateService;
        private readonly IMapper _mapper;

        public FiatExchangeRateQueryHandler(IBotExchangeRateService botExchangeRateService, IMapper mapper)
        {
            _botExchangeRateService = botExchangeRateService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FiatExchangeRateQueryResult>> Handle(FiatExchangeRateQuery request, CancellationToken cancellationToken)
        {
            var results = await _botExchangeRateService.GetUsdExchangeRateAgainstThaiBahtAsync(request.DateTime);
            var reports = results.Select(e => _mapper.Map<FiatExchangeRateQueryResult>(e));
            return reports;
        }
    }
}
