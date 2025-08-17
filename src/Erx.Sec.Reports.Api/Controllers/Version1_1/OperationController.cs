using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Operations.Commands.GenerateTaxInvoiceCommand;
using Erx.Sec.Reports.Application.Operations.Commands.GenerateWithdrawTaxInvoiceCommand;
using Erx.Sec.Reports.Application.Operations.Commands.ReIssueTaxInvoiceCommand;
using Erx.Sec.Reports.Application.Operations.Commands.ReIssueWithdrawTaxInvoiceCommand;
using Erx.Sec.Reports.Application.Operations.Commands.UploadDailyReconciliationReportCommand;
using Erx.Sec.Reports.Application.Operations.Commands.VoidTaxInvoiceCommand;
using Erx.Sec.Reports.Application.Operations.Queries.DailyCashReconciliationReportQuery;
using Erx.Sec.Reports.Application.Operations.Queries.DailyReconciliationReportBySymbolQuery;
using Erx.Sec.Reports.Application.Operations.Queries.DownloadTaxInvoiceQuery;
using Erx.Sec.Reports.Application.Operations.Queries.DownloadWithdrawTaxInvoiceQuery;
using Erx.Sec.Reports.Application.Operations.Queries.TaxInvoiceQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("[controller]")]
    [Route("{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class OperationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public OperationController(IMediator mediator, IDateTimeProvider dateTimeProvider)
        {
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        [HttpGet]
        [Route("DailyReconciliation/{symbol}")]
        public async Task<IActionResult> DailyTokenReconciliationAsync([FromQuery] string date, [FromRoute] string symbol, CancellationToken token)
        {
            if (string.Equals(symbol, "thb", StringComparison.InvariantCultureIgnoreCase))
            {
                var cashReconciliationReport = await _mediator.Send(new DailyCashReconciliationReportQuery
                {
                    DateTime = date ?? _dateTimeProvider.ThaiTime.ToString("yyyy-MM-dd")
                }, token);
                return Ok(cashReconciliationReport);
            }

            var tokenReconciliationReport = await _mediator.Send(new DailyReconciliationReportBySymbolQuery
            {
                DateTime = date ?? _dateTimeProvider.ThaiTime.ToString("yyyy-MM-dd"),
                Symbol = symbol
            }, token);
            return Ok(tokenReconciliationReport);
        }

        [HttpPost]
        [Route("DailyReconciliation")]
        public async Task<IActionResult> CreateDailyCashReconciliationAsync([FromQuery] string date, CancellationToken token)
        {
            await _mediator.Send(new UploadDailyReconciliationReportCommand
            {
                DateTime = date ?? _dateTimeProvider.ThaiTime.ToString("yyyy-MM-dd")
            }, token);
            return Ok();
        }

        [HttpPost]
        [Route("TaxInvoice")]
        public async Task<IActionResult> GenerateTaxInvoiceAsync([FromQuery] string date, CancellationToken token)
        {
            await _mediator.Send(new GenerateTaxInvoiceCommand
            {
                DateTime = date
            }, token);
            return Ok();
        }

        [HttpPost]
        [Route("TaxInvoice/ReIssue")]
        public async Task<IActionResult> GenerateTaxInvoiceAsync([FromQuery] string date, [FromQuery] string investorId, CancellationToken token)
        {
            var result = await _mediator.Send(new ReIssueTaxInvoiceCommand
            {
                DateTime = date,
                InvestorId = investorId
            }, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("TaxInvoice/Void")]
        public async Task<IActionResult> VoidTaxInvoiceAsync([FromBody] VoidTaxInvoiceCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("TaxInvoice")]
        public async Task<IActionResult> GetTaxInvoiceAsync([FromQuery] string fromDate, [FromQuery] string toDate, [FromQuery] string email, CancellationToken token)
        {
            var results = await _mediator.Send(new TaxInvoiceQuery
            {
                EmailAddress = email,
                FromDate = fromDate,
                ToDate = toDate
            }, token);
            return Ok(results);
        }

        [HttpGet]
        [Route("TaxInvoice/Download")]
        public async Task<IActionResult> DownloadTaxInvoiceAsync([FromQuery] string documentNo, [FromQuery] string issueDate, [FromQuery] bool isPrinted, CancellationToken token)
        {
            var result = await _mediator.Send(new DownloadTaxInvoiceQuery
            {
                IssueDate = issueDate,
                DocumentNo = documentNo,
                IsPrinted = isPrinted
            }, token);
            if (result is null) return NotFound(null);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

        [HttpPost]
        [Route("WithdrawTaxInvoice")]
        public async Task<IActionResult> GenerateWithdrawTaxInvoiceAsync([FromQuery] string date, CancellationToken token)
        {
            await _mediator.Send(new GenerateWithdrawTaxInvoiceCommand
            {
                DateTime = date
            }, token);
            return Ok();
        }

        [HttpPost]
        [Route("WithdrawTaxInvoice/ReIssue")]
        public async Task<IActionResult> GenerateWithdrawTaxInvoiceAsync([FromQuery] string date, [FromQuery] string investorId, CancellationToken token)
        {
            var result = await _mediator.Send(new ReIssueWithdrawTaxInvoiceCommand
            {
                DateTime = date,
                InvestorId = investorId
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Route("WithdrawTaxInvoice/Download")]
        public async Task<IActionResult> DownloadWithdrawTaxInvoiceAsync([FromQuery] string documentNo, [FromQuery] string issueDate, [FromQuery] bool isPrinted, CancellationToken token)
        {
            var result = await _mediator.Send(new DownloadWithdrawTaxInvoiceQuery
            {
                IssueDate = issueDate,
                DocumentNo = documentNo,
                IsPrinted = isPrinted
            }, token);
            if (result is null) return NotFound(null);
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return File(new MemoryStream(result.Bytes), result.ContentType, result.FileName);
        }

    }
}
