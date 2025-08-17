using Erx.Sec.Reports.Api.HostedServices;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.GeneratedCustomerWalletsReportQuery;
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
    public class CustomerWalletController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Channel<ReportingChannelModel> _channel;

        public CustomerWalletController(IMediator mediator, Channel<ReportingChannelModel> channel)
        {
            _mediator = mediator;
            _channel = channel;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new CreateCustomerWalletsReportCommand
            {
                DateTime = datetime
            });
            await _mediator.Send(new CreateCustomerColdWalletReportCommand
            {
                DateTime = datetime
            });
            return Ok();
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new GeneratedCustomerWalletsReportQuery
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
                ReportName = "customerWallets"
            });

            return Ok();
        }

        [HttpPost]
        [Route("Manual")]
        public async Task<IActionResult> ManualAsync([FromQuery] string datetime, [FromQuery] bool isOverwrite)
        {
            await _mediator.Send(new CreateCustomerWalletsReportCommand
            {
                DateTime = datetime
            });
            await _mediator.Send(new CreateCustomerColdWalletReportCommand
            {
                DateTime = datetime
            });
            await _mediator.Send(new GenerateCustomerWalletsReportCommand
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
            await _mediator.Send(new UploadGeneratedCustomerWalletsReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }

        [HttpPost]
        [Route("Import")]
        public async Task<IActionResult> ImportWalletsAsync()
        {
            await _channel.Writer.WriteAsync(new ReportingChannelModel
            {
                ReportName = "importCustomerWallets"
            });

            return Ok();
        }

        [HttpPost]
        [Route("Manual/Import")]
        public async Task<IActionResult> ManualImportWalletsAsync()
        {
            await _mediator.Send(new ImportWalletCommand());

            return Ok();
        }
    }
}
