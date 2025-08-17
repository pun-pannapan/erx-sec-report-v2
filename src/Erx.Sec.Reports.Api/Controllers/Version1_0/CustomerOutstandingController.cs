using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.CreateDailyCustomerOutstandingReportCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingJsonReportQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class CustomerOutstandingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerOutstandingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("SendOutstandingEmail")]
        public IActionResult SendOutstandingEmailAsync([FromQuery] string datetime, [FromQuery] bool isSendingEmails = true)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new CreateCustomerOutstandingReportCommand
            {
                DateTime = datetime
            });
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync([FromQuery] string datetime)
        {
            var results = await _mediator.Send(new CustomerOutstandingJsonReportQuery
            {
                DateTime = datetime
            });
            return Ok(results);
        }

        [HttpGet]
        [Route("Download")]
        public async Task<IActionResult> GetFileAsync([FromQuery] string datetime, [FromQuery] string type)
        {
            var result = await _mediator.Send(new CustomerOutstandingFileReportQuery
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
            await _mediator.Send(new UploadCustomerOutstandingReportCommand
            {
                DateTime = datetime
            });

            return Ok();
        }

        [HttpPost]
        [Route("DailyReportEmail")]
        public async Task<IActionResult> DailyReportEmailAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new CreateDailyCustomerOutstandingReportCommand { DateTime = datetime });
            return Ok();
        }
    }
}
