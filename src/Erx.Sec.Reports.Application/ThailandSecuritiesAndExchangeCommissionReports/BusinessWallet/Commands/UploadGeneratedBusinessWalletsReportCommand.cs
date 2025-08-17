using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.GeneratedBusinessWalletsReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Commands
{
    public class UploadGeneratedBusinessWalletsReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedBusinessWalletsReportCommandHandler : AsyncRequestHandler<UploadGeneratedBusinessWalletsReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedBusinessWalletsReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedBusinessWalletsReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new GeneratedBusinessWalletsReportQuery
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
