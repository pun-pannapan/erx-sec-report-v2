using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.Configuration.Commands
{
    public class CreateConfigurationCommand : IRequest
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
    }

    internal class CreateConfigurationCommandHandler : AsyncRequestHandler<CreateConfigurationCommand>
    {
        private readonly ISecConfiguration _configuration;

        public CreateConfigurationCommandHandler(ISecConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override async Task Handle(CreateConfigurationCommand request, CancellationToken cancellationToken)
        {
            await _configuration.CreateAsync(request.Type, request.Value, request.Description);
        }
    }
}
