using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawFileReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class UploadDepositTransferWithdrawReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadDepositTransferWithdrawReportCommandHandler : AsyncRequestHandler<UploadDepositTransferWithdrawReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadDepositTransferWithdrawReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadDepositTransferWithdrawReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new DepositTransferWithdrawFileReportQuery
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
