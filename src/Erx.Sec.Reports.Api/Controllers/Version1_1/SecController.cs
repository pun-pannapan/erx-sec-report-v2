using Erx.Sec.Reports.Application.Sec.Commands.DecryptCommand;
using Erx.Sec.Reports.Application.Sec.Commands.EncryptCommand;
using Erx.Sec.Reports.Application.Sec.Commands.UploadCommand;
using Erx.Sec.Reports.Application.Sec.Queries.GetFailedLogQuery;
using Erx.Sec.Reports.Application.Sec.Queries.GetUploadStatusQuery;
using Erx.Sec.Reports.Application.Sec.Queries.MasterFileQuery;
using Erx.Sec.Reports.Application.Sec.Queries.TemplateFileQuery;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class SecController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SecController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("Template")]
        public async Task<IActionResult> GetTemplateFileAsync([FromQuery] string file, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new TemplateFileQuery
            {
                File = file
            }, cancellationToken);
            return File(result.Stream, result.ContentType, result.FileName);
        }

        [HttpGet]
        [Route("Master")]
        public async Task<IActionResult> GetMasterFileAsync([FromQuery] string file, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new MasterFileQuery
            {
                File = file
            }, cancellationToken);
            return File(result.Stream, result.ContentType, result.FileName);
        }

        [HttpGet]
        [Route("Status")]
        public async Task<IActionResult> GetStatusAsync([FromQuery] int page, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetUploadStatusQuery
            {
                Page = page
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Route("Status/{id}")]
        public async Task<IActionResult> GetFailedLogAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetFailedLogQuery
            {
                Id = id
            }, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("Encrypt/{datetime}")]
        public async Task<IActionResult> EncryptFileAsync([FromRoute] string datetime, [FromForm] IFormFile file, [FromQuery] bool isMonthly, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new EncryptCommand
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Stream = file.OpenReadStream(),
                DateTime = datetime,
                IsMonthly = isMonthly
            }, cancellationToken);
            return File(result.Stream, result.ContentType, result.FileName);
        }

        [HttpPost]
        [Route("Decrypt/{datetime}")]
        public async Task<IActionResult> DecryptFileAsync([FromRoute] string datetime, [FromForm] IFormFile file, [FromQuery] bool isMonthly, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DecryptCommand
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Stream = file.OpenReadStream(),
                DateTime = datetime,
                IsMonthly = isMonthly
            }, cancellationToken);
            return File(result.Stream, result.ContentType, result.FileName);
        }

        [HttpPost]
        [Route("Upload/{datetime}")]
        public async Task<IActionResult> UploadAsync([FromRoute] string datetime, [FromForm] IFormFile file, [FromQuery] bool isMonthly, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UploadCommand
            {
                DateTime = datetime,
                IsMonthly = isMonthly,
                FileName = file.FileName,
                ContentType = file.ContentType,
                Stream = file.OpenReadStream()
            }, cancellationToken);

            return Ok();
        }
    }
}
