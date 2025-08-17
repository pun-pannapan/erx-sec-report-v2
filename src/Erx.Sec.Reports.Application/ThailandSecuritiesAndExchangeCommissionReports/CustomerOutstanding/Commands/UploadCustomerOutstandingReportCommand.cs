using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingFileReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands
{
    public class UploadCustomerOutstandingReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadCustomerOutstandingReportCommandHandler : AsyncRequestHandler<UploadCustomerOutstandingReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadCustomerOutstandingReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadCustomerOutstandingReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new CustomerOutstandingFileReportQuery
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
