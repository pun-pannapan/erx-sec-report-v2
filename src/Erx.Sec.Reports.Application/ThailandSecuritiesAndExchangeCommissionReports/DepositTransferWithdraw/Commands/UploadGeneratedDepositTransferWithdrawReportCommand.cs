using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Operations.Commands.UploadFileCommand;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.GeneratedDepositTransferWithdrawReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class UploadGeneratedDepositTransferWithdrawReportCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UploadGeneratedDepositTransferWithdrawReportCommandHandler : AsyncRequestHandler<UploadGeneratedDepositTransferWithdrawReportCommand>
    {
        private readonly IMediator _mediator;

        public UploadGeneratedDepositTransferWithdrawReportCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override async Task Handle(UploadGeneratedDepositTransferWithdrawReportCommand request, CancellationToken cancellationToken)
        {
            var results = await _mediator.Send(new GeneratedDepositTransferWithdrawReportQuery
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
