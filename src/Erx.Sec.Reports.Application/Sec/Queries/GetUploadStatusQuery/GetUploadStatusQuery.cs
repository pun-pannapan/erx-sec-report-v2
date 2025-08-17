using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.GetUploadStatusQuery
{
    public class GetUploadStatusQuery : IRequest<List<GetUploadStatusQueryResult>>
    {
        public int Page { get; set; }
    }

    internal class GetUploadStatusQueryHandler : IRequestHandler<GetUploadStatusQuery, List<GetUploadStatusQueryResult>>
    {
        private readonly ISecService _secService;
        private readonly IMapper _mapper;

        public GetUploadStatusQueryHandler(ISecService secService, IMapper mapper)
        {
            _secService = secService;
            _mapper = mapper;
        }

        public async Task<List<GetUploadStatusQueryResult>> Handle(GetUploadStatusQuery request, CancellationToken cancellationToken)
        {
            var result = await _secService.GetStatus(request.Page);
            var response = _mapper.Map<List<GetUploadStatusQueryResult>>(result);

            return response;
        }
    }
}
