using Erx.Sec.Reports.Api.HostedServices;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands.CreateTradeReportByDbCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GeneratedTradeBookReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GetTradesByDbQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class TradeBookController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Channel<ReportingChannelModel> _channel;

        public TradeBookController(IMediator mediator, Channel<ReportingChannelModel> channel)
        {
            _mediator = mediator;
            _channel = channel;
        }

        [HttpGet]
        public async Task<IActionResult> GetTradesAsync([FromQuery] string datetime, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetTradesByDbQuery
            {
                DateTime = datetime
            }, cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTradeBookAsync([FromQuery] string datetime, [FromQuery] bool isOverwrite, CancellationToken cancellationToken)
        {
            await _mediator.Send(new CreateTradeReportByDbCommand
            {
                DateTime = datetime
            }, cancellationToken);

            await _mediator.Send(new GenerateTradeBookReportCommand
            {
                DateTime = datetime,
                IsOverwrite = isOverwrite
            }, cancellationToken);

            return Ok();
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new GeneratedTradeBookReportQuery
            {
                DateTime = datetime,
                Type = type
            });

            if (result is null) return NotFound(null);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpPost]
        [Route("Queue")]
        public async Task<IActionResult> QueueJobAsync([FromQuery] string datetime, [FromQuery] bool isOverwrite)
        {
            await _channel.Writer.WriteAsync(new ReportingChannelModel
            {
                DateTime = datetime,
                IsOverwrite = isOverwrite,
                ReportName = "tradeBook"
            });

            return Ok();
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> UploadFileAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new UploadGeneratedTradeBookReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }

        [HttpPost]
        [Route("Queue/TradeConfirmation")]
        public async Task<IActionResult> QueueTradeConfirmationJobAsync([FromQuery] string datetime)
        {
            await _channel.Writer.WriteAsync(new ReportingChannelModel
            {
                DateTime = datetime,
                ReportName = "dailyTradeConfirmation"
            });

            return Ok();
        }

        [HttpPost]
        [Route("TradeConfirmation")]
        public async Task<IActionResult> GenerateTradeConfirmationAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new TradeConfirmationEmailCommand
            {
                DateTime = datetime
            });
            return Ok();
        }
    }
}
