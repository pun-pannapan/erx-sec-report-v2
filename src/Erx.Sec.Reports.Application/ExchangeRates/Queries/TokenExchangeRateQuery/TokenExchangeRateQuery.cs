using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ExchangeRates.Queries.TokenExchangeRateQuery
{
    public class TokenExchangeRateQuery : IRequest<IEnumerable<TokenExchangeRateQueryResult>>
    {
        public DateTime DateTime { get; set; }
        public string[] Tokens { get; set; }
    }

    internal class TokenExchangeRateQueryHandler : IRequestHandler<TokenExchangeRateQuery, IEnumerable<TokenExchangeRateQueryResult>>
    {
        private readonly ITokenExchangeRateService _tokenExchangeRateService;
        private readonly IMapper _mapper;

        public TokenExchangeRateQueryHandler(ITokenExchangeRateService tokenExchangeRateService, IMapper mapper)
        {
            _tokenExchangeRateService = tokenExchangeRateService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TokenExchangeRateQueryResult>> Handle(TokenExchangeRateQuery request, CancellationToken cancellationToken)
        {
            var results = await _tokenExchangeRateService.GetExchangeRateAgainstUsdAsync(request.DateTime, request.Tokens);
            var reports = results.Select(e => _mapper.Map<TokenExchangeRateQueryResult>(e));
            return reports;
        }
    }
}
