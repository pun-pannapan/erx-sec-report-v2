using Erx.Sec.Reports.Application.Blockchain.Commands.PublishCaptableCommand;
using Erx.Sec.Reports.Application.Blockchain.Commands.PublishTradeDataCommand;
using Erx.Sec.Reports.Application.Blockchain.Queries.CaptableQuery;
using Erx.Sec.Reports.Application.Blockchain.Queries.TradeDataQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class BlockchainController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BlockchainController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("Captable")]
        public async Task<IActionResult> GetCaptableDataTaskAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new CaptableQuery
            {
                DateTime = datetime
            }, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("Captable")]
        public async Task<IActionResult> PublishCaptableAsync([FromQuery] string datetime, CancellationToken token)
        {
            await _mediator.Send(new PublishCaptableCommand
            {
                DateTime = datetime
            }, token);
            return Ok();
        }

        [HttpGet]
        [Route("Trade")]
        public async Task<IActionResult> GetTradeDataTaskAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new TradeDataQuery
            {
                DateTime = datetime
            }, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("Trade")]
        public async Task<IActionResult> PublishTradeDataTaskAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new PublishTradeDataCommand
            {
                DateTime = datetime
            }, token);
            return Ok(result);
        }
    }
}
