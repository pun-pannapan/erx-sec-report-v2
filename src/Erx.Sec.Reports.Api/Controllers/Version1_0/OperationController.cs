using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.DecryptFileCommand;
using Erx.Sec.Reports.Application.Operations.Commands.EncryptFileCommand;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.Sec.Reports.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class OperationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OperationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("Encrypt")]
        public async Task<IActionResult> EncryptFileAsync()
        {
            await using var ms = new MemoryStream();
            var file = Request.Form.Files.FirstOrDefault();
            if (file is not null)
            {
                await file.OpenReadStream().CopyToAsync(ms);
            }

            Request.Form.TryGetValue("datetime", out var datetime);
            var result = await _mediator.Send(new EncryptFileCommand
            {
                DateTime = datetime,
                Bytes = ms.ToArray(),
                FileName = Request.Form.Files["file"]?.FileName
            });
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpPost]
        [Route("Decrypt")]
        public async Task<IActionResult> DecryptFileAsync()
        {
            await using var ms = new MemoryStream();
            var file = Request.Form.Files.FirstOrDefault();
            if (file is not null)
            {
                await file.OpenReadStream().CopyToAsync(ms);
            }

            Request.Form.TryGetValue("datetime", out var datetime);
            var result = await _mediator.Send(new DecryptFileCommand
            {
                DateTime = datetime,
                Bytes = ms.ToArray(),
                FileName = Request.Form.Files["file"]?.FileName
            });
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> UploadFileAsync()
        {
            await using var ms = new MemoryStream();
            var file = Request.Form.Files.FirstOrDefault();
            if (file is not null)
            {
                await file.OpenReadStream().CopyToAsync(ms);
            }

            await _mediator.Send(new UploadFileCommand
            {
                Bytes = ms.ToArray(),
                FileName = Request.Form.Files["file"]?.FileName
            });

            return Ok();
        }
    }
}
