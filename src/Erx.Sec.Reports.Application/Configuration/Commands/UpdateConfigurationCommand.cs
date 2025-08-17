using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using Serilog;

namespace Erx.Sec.Reports.Application.Configuration.Commands
{
    public class UpdateConfigurationCommand : IRequest
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
    }

    internal class UpdateConfigurationCommandHandler : AsyncRequestHandler<UpdateConfigurationCommand>
    {
        private readonly ISecConfiguration _configuration;
        private readonly ILogger _logger;

        public UpdateConfigurationCommandHandler(ISecConfiguration configuration, ILogger logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task Handle(UpdateConfigurationCommand request, CancellationToken cancellationToken)
        {
            var query = await _configuration.GetAsync(request.Type);
            var config = query.FirstOrDefault(e => e.Id == request.Id);

            if (config is null)
            {
                _logger.Warning("Configuration not found {Type}, {Id}", request.Type, request.Id);
                throw new ArgumentException("Configuration not found");
            }

            config.Value = request.Value;
            config.Description = request.Description;

            await _configuration.UpdateAsync(config);
        }
    }
}
