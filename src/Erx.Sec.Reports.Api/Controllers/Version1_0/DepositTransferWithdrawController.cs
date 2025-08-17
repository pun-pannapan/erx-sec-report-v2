using System.IO;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawJsonReportQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.Sec.Reports.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class DepositTransferWithdrawController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DepositTransferWithdrawController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync([FromQuery] string datetime)
        {
            var results = await _mediator.Send(new DepositTransferWithdrawJsonReportQuery
            {
                DateTime = datetime
            });
            return Ok(results);
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new DepositTransferWithdrawFileReportQuery
            {
                DateTime = datetime,
                Type = type
            });

            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> UploadFileAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new UploadDepositTransferWithdrawReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }

        [HttpPatch]
        [Route("UpdateFees")]
        public async Task<IActionResult> UpdateFeesAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new UpdateFeeThaiBahtCommand
            {
                DateTime = datetime
            });
            return Ok();
        }
    }
}
