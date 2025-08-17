using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletFileReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands
{
    public class UploadCustomerWalletsReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadCustomerWalletsReportCommandHandler : AsyncRequestHandler<UploadCustomerWalletsReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadCustomerWalletsReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadCustomerWalletsReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new CustomerWalletFileReportQuery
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
