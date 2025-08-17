using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryCsvQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryPdfQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryCsvQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryPdfQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.TradeHistoryQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.TransferHistoryCsvQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.TransferHistoryPdfQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.TransferHistoryQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryCsvQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryPdfQuery;
using Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("s/{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class TransactionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TransactionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize]
        [Route("Trades")]
        public async Task<IActionResult> GetTradeHistoryAsync([FromQuery] TradeHistory request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new TradeHistoryQuery
            {
                FromDateTime = request.FromDateTime,
                InstrumentId = request.InstrumentId,
                Page = request.Page,
                PageSize = request.PageSize,
                Side = request.Side,
                ToDateTime = request.ToDateTime
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("Trades/csv/download")]
        public async Task<IActionResult> DownloadTradeHistoryCsvAsync([FromQuery] TradeHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new TradeHistoryCsvQuery
            {
                FromDateTime = request.FromDateTime,
                InstrumentId = request.InstrumentId,
                Side = request.Side,
                ToDateTime = request.ToDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize]
        [Route("Trades/pdf/download")]
        public async Task<IActionResult> DownloadTradeHistoryPdfAsync([FromQuery] TradeHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new TradeHistoryPdfQuery
            {
                FromDateTime = request.FromDateTime,
                InstrumentId = request.InstrumentId,
                Side = request.Side,
                ToDateTime = request.ToDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize]
        [Route("Deposits")]
        public async Task<IActionResult> GetDepositHistoryAsync([FromQuery] DepositHistory request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DepositHistoryQuery
            {
                Status = request.Status,
                ProductId = request.ProductId,
                Page = request.Page,
                PageSize = request.PageSize,
                ToDateTime = request.ToDateTime,
                FromDateTime = request.FromDateTime
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("Deposits/csv/download")]
        public async Task<IActionResult> DownloadTradeHistoryCsvAsync([FromQuery] DepositHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DepositHistoryCsvQuery
            {
                Status = request.Status,
                ProductId = request.ProductId,
                ToDateTime = request.ToDateTime,
                FromDateTime = request.FromDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize]
        [Route("Deposits/pdf/download")]
        public async Task<IActionResult> DownloadTradeHistoryPdfAsync([FromQuery] DepositHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DepositHistoryPdfQuery
            {
                Status = request.Status,
                ProductId = request.ProductId,
                ToDateTime = request.ToDateTime,
                FromDateTime = request.FromDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize]
        [Route("Withdraws")]
        public async Task<IActionResult> GetWithdrawHistoryAsync([FromQuery] WithdrawHistory request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new WithdrawHistoryQuery
            {
                ProductId = request.ProductId,
                FromDateTime = request.FromDateTime,
                Page = request.Page,
                PageSize = request.PageSize,
                ToDateTime = request.ToDateTime,
                Status = request.Status
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("Withdraws/csv/download")]
        public async Task<IActionResult> DownloadWithdrawHistoryCsvAsync([FromQuery] WithdrawHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new WithdrawHistoryCsvQuery
            {
                Status = request.Status,
                ProductId = request.ProductId,
                ToDateTime = request.ToDateTime,
                FromDateTime = request.FromDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize]
        [Route("Withdraws/pdf/download")]
        public async Task<IActionResult> DownloadWithdrawHistoryPdfAsync([FromQuery] WithdrawHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new WithdrawHistoryPdfQuery
            {
                Status = request.Status,
                ProductId = request.ProductId,
                ToDateTime = request.ToDateTime,
                FromDateTime = request.FromDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize]
        [Route("Transfers")]
        public async Task<IActionResult> GetTransferHistoryAsync([FromQuery] TransferHistory request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new TransferHistoryQuery
            {
                State = request.State,
                ProductId = request.ProductId,
                Type = request.Type,
                FromDateTime = request.FromDateTime,
                Page = request.Page,
                PageSize = request.PageSize,
                ToDateTime = request.ToDateTime
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        [Route("Transfers/csv/download")]
        public async Task<IActionResult> DownloadTransfersHistoryCsvAsync([FromQuery] TransferHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new TransferHistoryCsvQuery
            {
                State = request.State,
                ProductId = request.ProductId,
                Type = request.Type,
                FromDateTime = request.FromDateTime,
                ToDateTime = request.ToDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpGet]
        [Authorize]
        [Route("Transfers/pdf/download")]
        public async Task<IActionResult> DownloadTransfersHistoryPdfAsync([FromQuery] TransferHistoryDownload request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new TransferHistoryPdfQuery
            {
                State = request.State,
                ProductId = request.ProductId,
                Type = request.Type,
                FromDateTime = request.FromDateTime,
                ToDateTime = request.ToDateTime
            }, cancellationToken);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }
    }
}
