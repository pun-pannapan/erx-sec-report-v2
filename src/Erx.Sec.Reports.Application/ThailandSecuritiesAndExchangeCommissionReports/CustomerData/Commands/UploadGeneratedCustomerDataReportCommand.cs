using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.GeneratedCustomerDataReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands
{
    public class UploadGeneratedCustomerDataReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedCustomerDataReportCommandHandler : AsyncRequestHandler<UploadGeneratedCustomerDataReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedCustomerDataReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedCustomerDataReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new GeneratedCustomerDataReportQuery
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
