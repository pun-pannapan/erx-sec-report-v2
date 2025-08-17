using System.IO;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationJsonReportQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.Sec.Reports.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class IdentificationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public IdentificationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new CreateIdentificationReportCommand
            {
                DateTime = datetime
            });
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync([FromQuery] string datetime)
        {
            var results = await _mediator.Send(new IdentificationJsonReportQuery
            {
                DateTime = datetime
            });
            return Ok(results);
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new IdentificationFileReportQuery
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
            await _mediator.Send(new UploadIdentificationReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }
    }
}
