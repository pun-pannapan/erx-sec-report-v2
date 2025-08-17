using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands.CreateDtwReportCommand
{
    public class CreateDtwReportCommand : IRequest<CreateDtwReportCommandResult>
    {
        public string DateTime { get; set; }
        public bool IsOverwrite { get; set; }
    }

    internal class CreateDtwReportCommandHandler : IRequestHandler<CreateDtwReportCommand, CreateDtwReportCommandResult>
    {
        private readonly IMediator _mediator;
        private readonly IEmailService _emailService;
        private readonly ISecConfiguration _configuration;

        public CreateDtwReportCommandHandler(IMediator mediator, IEmailService emailService, ISecConfiguration configuration)
        {
            _mediator = mediator;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<CreateDtwReportCommandResult> Handle(CreateDtwReportCommand request, CancellationToken cancellationToken)
        {
            var depositResult = await _mediator.Send(new CreateDepositRecordsCommand.CreateDepositRecordsCommand
            {
                DateTime = request.DateTime
            }, cancellationToken);

            var withdrawResult = await _mediator.Send(new CreateWithdrawRecordsCommand.CreateWithdrawRecordsCommand
            {
                DateTime = request.DateTime
            }, cancellationToken);

            var transferResult = await _mediator.Send(new CreateTransferRecordsCommand.CreateTransferRecordsCommand
            {
                DateTime = request.DateTime
            }, cancellationToken);

            await _mediator.Send(new UpdateFeeThaiBahtCommand
            {
                DateTime = request.DateTime
            }, cancellationToken);

            await _mediator.Send(new GenerateDepositTransferWithdrawReportCommand
            {
                DateTime = request.DateTime,
                IsOverwrite = request.IsOverwrite
            }, cancellationToken);

            var sb = new StringBuilder("SEC DTW Report:<br>");
            sb.Append("-------------- Deposits --------------<br>");
            sb.Append($"Report Total: {depositResult.Total}<br>");
            sb.Append($"Success Total: {depositResult.Success}<br>");
            sb.Append($"Failed Total: {depositResult.Failed}<br><br>");
            sb.Append(string.Join("<br>", depositResult.Errors));
            sb.Append("<br>");

            sb.Append("-------------- Withdraws --------------<br>");
            sb.Append($"Report Total: {withdrawResult.Total}<br>");
            sb.Append($"Success Total: {withdrawResult.Success}<br>");
            sb.Append($"Failed Total: {withdrawResult.Failed}<br><br>");
            sb.Append(string.Join("<br>", withdrawResult.Errors));
            sb.Append("<br>");

            sb.Append("<br>-------------- Transfer --------------<br>");
            sb.Append($"Report Total: {transferResult.Total}<br>");
            sb.Append($"Success Total: {transferResult.Success}<br>");
            sb.Append($"Failed Total: {transferResult.Failed}<br><br>");
            sb.Append(string.Join("<br>", transferResult.Errors));

            var emails = await _configuration.GetDailyTradeConfirmationResultListAsync();
            await _emailService.SendEmailAsync("SEC DTW Report Result", sb.ToString(), emails.Select(e => e.Value).ToArray());

            return new CreateDtwReportCommandResult();
        }
    }
}
