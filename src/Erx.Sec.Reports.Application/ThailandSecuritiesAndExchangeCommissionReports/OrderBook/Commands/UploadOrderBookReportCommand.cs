using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookFileReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class UploadOrderBookReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadOrderBookReportCommandHandler : AsyncRequestHandler<UploadOrderBookReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadOrderBookReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadOrderBookReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new OrderBookFileReportQuery
            {
                DateTime = request.DateTime
            }, cancellationToken);

            await _mediator.Send(new UploadFileCommand
            {
                Bytes = results.Bytes,
                FileName = results.FileName
            }, cancellationToken);
        }
    }
}
