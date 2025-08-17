using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.GeneratedIdentificationReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands
{
    public class UploadGeneratedIdentificationReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedIdentificationReportCommandHandler : AsyncRequestHandler<UploadGeneratedIdentificationReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedIdentificationReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedIdentificationReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new GeneratedIdentificationReportQuery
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
