using Erx.Sec.Reports.Api.HostedServices;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.GeneratePdfOutstandingReportCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GenerateCustomerHoldingReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GeneratedCustomerOutstandingReportQuery;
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
    public class CustomerOutstandingController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Channel<ReportingChannelModel> _channel;

        public CustomerOutstandingController(IMediator mediator, Channel<ReportingChannelModel> channel)
        {
            _mediator = mediator;
            _channel = channel;
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new GeneratedCustomerOutstandingReportQuery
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
                ReportName = "customerOutstanding"
            });

            return Ok();
        }

        [HttpPost]
        [Route("Manual")]
        public async Task<IActionResult> ManualAsync([FromQuery] string datetime, [FromQuery] bool isOverwrite)
        {
            await _mediator.Send(new GenerateCustomerOutstandingReportCommand
            {
                DateTime = datetime,
                IsOverwrite = isOverwrite
            });

            return Ok();
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> UploadFileAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new UploadGeneratedCustomerOutstandingReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }

        [HttpPost]
        [Route("Queue/GenerateOutstandingAssets")]
        public async Task<IActionResult> GenerateOutstandingAssetsQueueAsync([FromQuery] string datetime, CancellationToken token)
        {
            await _channel.Writer.WriteAsync(new ReportingChannelModel
            {
                DateTime = datetime,
                ReportName = "GenerateOutstandingAssets"
            }, token);
            return Ok();
        }

        [HttpPost]
        [Route("Queue/SendOutstandingEmails")]
        public async Task<IActionResult> SendOutstandingEmailsQueueAsync([FromQuery] string datetime, CancellationToken token)
        {
            await _channel.Writer.WriteAsync(new ReportingChannelModel
            {
                DateTime = datetime,
                ReportName = "SendOutstandingEmails"
            }, token);
            return Ok();
        }

        [HttpGet]
        [Route("GenerateOutstandingAssets")]
        public async Task<IActionResult> GetGenerateOutstandingAssetsAsync([FromQuery] string datetime, CancellationToken token)
        {
            await _mediator.Send(new GenerateCustomerHoldingReportQuery
            {
                DateTime = datetime
            }, token);
            return Ok();
        }

        [HttpPost]
        [Route("GenerateOutstandingAssets")]
        public async Task<IActionResult> GenerateOutstandingAssetsAsync([FromQuery] string datetime, CancellationToken token)
        {
            await _mediator.Send(new GenerateCustomerHoldingReportCommand
            {
                DateTime = datetime
            }, token);
            return Ok();
        }

        [HttpPost]
        [Route("SendOutstandingEmails")]
        public async Task<IActionResult> SendOutstandingEmailAsync([FromQuery] string datetime, CancellationToken token)
        {
            await _mediator.Send(new SendOutstandingAssetsEmail
            {
                DateTime = datetime
            }, token);
            return Ok();
        }

        [HttpGet]
        [Route("Download/OutstandingAssets")]
        public async Task<IActionResult> SendOutstandingEmailByIdAsync([FromQuery] string id, [FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new GeneratePdfOutstandingReportCommand
            {
                DateTime = datetime,
                InvestorId = id
            }, token);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(result.Stream, "application/pdf", result.FileName);
        }
    }
}
