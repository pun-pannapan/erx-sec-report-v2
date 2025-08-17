using Erx.Sec.Reports.Api.HostedServices;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.GeneratedBusinessWalletsReportQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class BusinessWalletsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Channel<ReportingChannelModel> _channel;

        public BusinessWalletsController(IMediator mediator, Channel<ReportingChannelModel> channel)
        {
            _mediator = mediator;
            _channel = channel;
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new GeneratedBusinessWalletsReportQuery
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
                ReportName = "businessWallets"
            });

            return Ok();
        }

        [HttpPost]
        [Route("Manual")]
        public async Task<IActionResult> ManualAsync([FromQuery] string datetime, [FromQuery] bool isOverwrite)
        {
            await _mediator.Send(new CreateBusinessWalletsReportCommand
            {
                DateTime = datetime
            });

            await _mediator.Send(new GenerateBusinessWalletsReportCommand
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
            await _mediator.Send(new UploadGeneratedBusinessWalletsReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }
    }
}
