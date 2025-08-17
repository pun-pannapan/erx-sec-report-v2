using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Enums;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.MasterFileQuery
{
    public class MasterFileQuery : IRequest<MasterFileQueryResult>
    {
        public string File { get; set; }
    }

    internal class MasterFileQueryHandler : IRequestHandler<MasterFileQuery, MasterFileQueryResult>
    {
        private readonly ISecService _secService;

        public MasterFileQueryHandler(ISecService secService)
        {
            _secService = secService;
        }

        public async Task<MasterFileQueryResult> Handle(MasterFileQuery request, CancellationToken cancellationToken)
        {
            var file = Enum.Parse<MasterFile>(request.File, true);
            var result = await _secService.GetMasterFile(file);
            return new MasterFileQueryResult
            {
                ContentType = result.ContentType,
                FileName = result.FileName,
                Stream = result.Stream
            };
        }
    }
}
