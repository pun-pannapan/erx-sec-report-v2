using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.Configuration.Queries.GetConfigurationQuery
{
    public class ConfigurationQuery : IRequest<IEnumerable<ConfigurationQueryResult>>
    {
        public string Type { get; set; }
    }

    internal class ConfigurationQueryHandler : IRequestHandler<ConfigurationQuery, IEnumerable<ConfigurationQueryResult>>
    {
        private readonly ISecConfiguration _configuration;
        private readonly IMapper _mapper;

        public ConfigurationQueryHandler(ISecConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ConfigurationQueryResult>> Handle(ConfigurationQuery request, CancellationToken cancellationToken)
        {
            var types = await _configuration.GetAsync(request.Type);
            var results = types.Select(e => _mapper.Map<ConfigurationQueryResult>(e));
            return results;
        }
    }
}
