using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.GetFailedLogQuery
{
    public class GetFailedLogQuery : IRequest<List<GetFailedLogQueryResult>>
    {
        public string Id { get; set; }
    }

    internal class GetFailedLogQueryHandler : IRequestHandler<GetFailedLogQuery, List<GetFailedLogQueryResult>>
    {
        private readonly ISecService _secService;
        private readonly IMapper _mapper;

        public GetFailedLogQueryHandler(ISecService secService, IMapper mapper)
        {
            _secService = secService;
            _mapper = mapper;
        }

        public async Task<List<GetFailedLogQueryResult>> Handle(GetFailedLogQuery request, CancellationToken cancellationToken)
        {
            var result = await _secService.GetFailedLog(request.Id);
            var response = _mapper.Map<List<GetFailedLogQueryResult>>(result.Logs.OrderBy(e => e.Row));
            return response;
        }
    }
}
