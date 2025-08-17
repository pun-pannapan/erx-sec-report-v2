using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.GeneratedCustomerWalletsReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands
{
    public class UploadGeneratedCustomerWalletsReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedCustomerWalletsReportCommandHandler : AsyncRequestHandler<UploadGeneratedCustomerWalletsReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedCustomerWalletsReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedCustomerWalletsReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new GeneratedCustomerWalletsReportQuery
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
