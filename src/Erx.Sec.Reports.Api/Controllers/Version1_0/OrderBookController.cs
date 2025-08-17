using System.IO;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookJsonReportQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.Sec.Reports.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class OrderBookController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderBookController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync([FromQuery] string datetime)
        {
            var results = await _mediator.Send(new OrderBookJsonReportQuery
            {
                DateTime = datetime
            });
            return Ok(results);
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new OrderBookFileReportQuery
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
            await _mediator.Send(new UploadOrderBookReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }
    }
}
