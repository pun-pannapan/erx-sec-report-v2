using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationFileReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands
{
    public class UploadIdentificationReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadIdentificationReportCommandHandler : AsyncRequestHandler<UploadIdentificationReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadIdentificationReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadIdentificationReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new IdentificationFileReportQuery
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
