using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.Configuration.Queries.GetConfigurationTypeQuery
{
    public class ConfigurationTypeQuery : IRequest<IEnumerable<ConfigurationTypeQueryResult>>
    {
    }

    internal class ConfigurationTypeQueryHandler : IRequestHandler<ConfigurationTypeQuery, IEnumerable<ConfigurationTypeQueryResult>>
    {
        private readonly ISecConfiguration _configuration;

        public ConfigurationTypeQueryHandler(ISecConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<ConfigurationTypeQueryResult>> Handle(ConfigurationTypeQuery request, CancellationToken cancellationToken)
        {
            var types = await _configuration.GetTypeAsync();
            var result = types.Select(e => new ConfigurationTypeQueryResult
            {
                Type = e
            });
            return result;
        }
    }
}
