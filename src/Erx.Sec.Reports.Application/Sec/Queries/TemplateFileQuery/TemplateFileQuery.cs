using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Enums;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Sec.Queries.TemplateFileQuery
{
    public class TemplateFileQuery : IRequest<TemplateFileQueryResult>
    {
        public string File { get; set; }
    }

    internal class TemplateFileQueryHandler : IRequestHandler<TemplateFileQuery, TemplateFileQueryResult>
    {
        private readonly ISecService _secService;

        public TemplateFileQueryHandler(ISecService secService)
        {
            _secService = secService;
        }

        public async Task<TemplateFileQueryResult> Handle(TemplateFileQuery request, CancellationToken cancellationToken)
        {
            var file = Enum.Parse<TemplateFile>(request.File, true);
            var result = await _secService.GetTemplateFile(file);
            return new TemplateFileQueryResult
            {
                ContentType = result.ContentType,
                FileName = result.FileName,
                Stream = result.Stream
            };
        }
    }
}
