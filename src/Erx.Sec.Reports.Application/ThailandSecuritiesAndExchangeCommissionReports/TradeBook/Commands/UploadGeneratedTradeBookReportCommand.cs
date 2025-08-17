using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GeneratedTradeBookReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands
{
    public class UploadGeneratedTradeBookReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedTradeBookReportCommandHandler : AsyncRequestHandler<UploadGeneratedTradeBookReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedTradeBookReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedTradeBookReportCommand request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var results = await _mediator.Send(new GeneratedTradeBookReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            if (results is null) throw new Exception("Report was not generated");

            await _mediator.Send(new UploadFileCommand
            {
                Bytes = results.Bytes,
                FileName = results.FileName
            }, cancellationToken);
        }
    }
}
