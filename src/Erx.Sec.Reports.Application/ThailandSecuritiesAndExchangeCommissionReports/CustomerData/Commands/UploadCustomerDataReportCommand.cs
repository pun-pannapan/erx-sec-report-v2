using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataFileReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands
{
    public class UploadCustomerDataReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadCustomerDataReportCommandHandler : AsyncRequestHandler<UploadCustomerDataReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadCustomerDataReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadCustomerDataReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new CustomerDataFileReportQuery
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
