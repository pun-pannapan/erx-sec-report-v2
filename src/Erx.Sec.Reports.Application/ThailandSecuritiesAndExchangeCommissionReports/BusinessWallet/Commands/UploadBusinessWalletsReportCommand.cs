using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletFileReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Commands
{
    public class UploadBusinessWalletsReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadBusinessWalletsReportCommandHandler : AsyncRequestHandler<UploadBusinessWalletsReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadBusinessWalletsReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadBusinessWalletsReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new BusinessWalletFileReportQuery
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
