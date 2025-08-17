using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Configuration.Commands;
using Erx.Sec.Reports.Application.Configuration.Queries.GetConfigurationQuery;
using Erx.Sec.Reports.Application.Configuration.Queries.GetConfigurationTypeQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.Sec.Reports.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ConfigurationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConfigurationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("Types")]
        public async Task<IActionResult> GetTypesAsync()
        {
            var result = await _mediator.Send(new ConfigurationTypeQuery());
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetConfigurationAsync([FromQuery] string type)
        {
            var result = await _mediator.Send(new ConfigurationQuery
            {
                Type = type
            });
            return Ok(result);
        }

        [HttpPatch]
        public async Task<IActionResult> PatchConfigurationAsync(UpdateConfigurationCommand request)
        {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CreateConfigurationAsync(CreateConfigurationCommand request)
        {
            await _mediator.Send(request);
            return Ok();
        }
    }
}
