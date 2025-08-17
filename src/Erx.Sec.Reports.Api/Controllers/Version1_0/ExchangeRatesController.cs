using Erx.Sec.Reports.Application.ExchangeRates.Commands;
using Erx.Sec.Reports.Application.ExchangeRates.Commands.UpdateInternalTokenExchangeRateCommand;
using Erx.Sec.Reports.Application.ExchangeRates.Queries.FiatExchangeRateQuery;
using Erx.Sec.Reports.Application.ExchangeRates.Queries.HistoricalRatesQuery;
using Erx.Sec.Reports.Application.ExchangeRates.Queries.InternalTokenExchangeRateQuery;
using Erx.Sec.Reports.Application.ExchangeRates.Queries.TokenExchangeRateQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [Route("s/{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExchangeRatesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("Fiats")]
        public async Task<IActionResult> GetFiatsAsync([FromQuery] string datetime, [FromQuery] string currency)
        {
            var results = await _mediator.Send(new FiatExchangeRateQuery
            {
                Currencies = currency?.Split(","),
                DateTime = DateTime.TryParseExact(datetime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal, out var dt)
                    ? dt
                    : DateTime.MinValue
            });

            return Ok(results);
        }

        [HttpGet]
        [Route("Tokens")]
        public async Task<IActionResult> GetTokensAsync([FromQuery] string datetime, [FromQuery] string token)
        {
            var results = await _mediator.Send(new TokenExchangeRateQuery
            {
                Tokens = token?.Split(","),
                DateTime = DateTime.TryParseExact(datetime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal, out var dt)
                    ? dt
                    : DateTime.MinValue
            });

            return Ok(results);
        }

        [HttpGet]
        [Route("InternalTokens")]
        public async Task<IActionResult> GetInternalTokenAsync([FromQuery] string datetime, [FromQuery] string token)
        {
            var results = await _mediator.Send(new InternalTokenExchangeRateQuery
            {
                Tokens = token?.Split(","),
                ThaiDateTime = DateTime.TryParseExact(datetime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal, out var dt)
                    ? dt
                    : DateTime.MinValue
            });
            return Ok(results);
        }

        [HttpPatch]
        [Route("Fiats")]
        public async Task<IActionResult> PatchFiatsAsync([FromQuery] string currency)
        {
            await _mediator.Send(new UpdateFiatExchangeRateCommand
            {
                Currencies = currency?.Split(",")
            });
            return Ok();
        }

        [HttpPatch]
        [Route("Tokens")]
        public async Task<IActionResult> PatchTokensAsync([FromQuery] string token)
        {
            await _mediator.Send(new UpdateTokenExchangeRateCommand
            {
                Tokens = token?.Split(",")
            });
            return Ok();
        }

        [HttpPatch]
        [Route("InternalTokens")]
        public async Task<IActionResult> PatchInternalTokensAsync([FromQuery] string datetime, [FromQuery] string token)
        {
            await _mediator.Send(new UpdateInternalTokenExchangeRateCommand
            {
                Tokens = token?.Split(","),
                ThaiDateTime = DateTime.TryParseExact(datetime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal, out var dt)
                    ? dt
                    : null
            });
            return Ok();
        }

        [HttpPost]
        [Route("SendEmails")]
        public async Task<IActionResult> SendEmailsAsync([FromQuery] string datetime)
        {
            await _mediator.Send(new SendEmailCommand
            {
                DateTime = DateTime.TryParseExact(datetime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal, out var dt)
                    ? dt
                    : DateTime.MinValue
            });
            return Ok();
        }

        [HttpGet]
        [Route("HistoricalRates")]
        public async Task<IActionResult> GetHistoricalRates(
            [FromQuery] string token,
            [FromQuery] string from,
            [FromQuery] string to,
            CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new HistoricalRatesQuery
            {
                Token = token,
                From = from,
                To = to
            }, cancellationToken);
            return Ok(results);
        }
    }
}
