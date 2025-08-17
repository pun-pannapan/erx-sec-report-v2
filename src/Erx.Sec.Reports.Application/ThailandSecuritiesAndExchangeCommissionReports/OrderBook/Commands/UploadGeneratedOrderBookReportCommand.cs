using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.GeneratedOrderBookReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class UploadGeneratedOrderBookReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedOrderBookReportCommandHandler : AsyncRequestHandler<UploadGeneratedOrderBookReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedOrderBookReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedOrderBookReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new GeneratedOrderBookReportQuery
            {
                DateTime = request.DateTime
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
