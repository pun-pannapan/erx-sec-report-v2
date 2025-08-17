using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.GeneratedCustomerOutstandingReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands
{
    public class UploadGeneratedCustomerOutstandingReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedCustomerOutstandingReportCommandHandler : AsyncRequestHandler<UploadGeneratedCustomerOutstandingReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedCustomerOutstandingReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedCustomerOutstandingReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new GeneratedCustomerOutstandingReportQuery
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
