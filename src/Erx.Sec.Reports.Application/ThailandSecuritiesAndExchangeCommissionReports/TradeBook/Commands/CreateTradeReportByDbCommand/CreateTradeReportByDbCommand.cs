using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.GetTradeBookByDbQuery;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands.CreateTradeReportByDbCommand
{
    public class CreateTradeReportByDbCommand : IRequest<CreateTradeReportByDbCommandResult>
    {
        public string DateTime { get; set; }
    }

    internal class CreateTradeReportByDbCommandHandler : IRequestHandler<CreateTradeReportByDbCommand, CreateTradeReportByDbCommandResult>
    {
        private readonly IMediator _mediator;
        private readonly ISecRepository<Domain.Models.TradeBook> _secTradeBookRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateTradeReportByDbCommandHandler(
            IMediator mediator,
            ISecRepository<Domain.Models.TradeBook> secTradeBookRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _mediator = mediator;
            _secTradeBookRepository = secTradeBookRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<CreateTradeReportByDbCommandResult> Handle(CreateTradeReportByDbCommand request, CancellationToken cancellationToken)
        {
            var tradeBooks = await _mediator.Send(new GetTradeBookByDbQuery
            {
                DateTime = request.DateTime
            }, cancellationToken);

            var tradeIds = tradeBooks.TradeBooks.Select(e => e.TradeNo).ToList();
            var datetime = _dateTimeProvider.Parse(request.DateTime).ToString("yyyyMMdd");
            var currentTradeBooks = (await _secTradeBookRepository.QueryDefinitionAsync(e =>
                    e.Where(f => f.SecReportDate == datetime && tradeIds.Contains(f.TradeNo)),
                cancellationToken))
                .ToList();

            foreach (var tradeBook in tradeBooks.TradeBooks)
            {
                var current = currentTradeBooks.FirstOrDefault(e => e.TradeNo == tradeBook.TradeNo);
                if (current is null)
                {
                    await _secTradeBookRepository.CreateEntityAsync(tradeBook);
                    continue;
                }

                tradeBook.Id = current.Id;
                await _secTradeBookRepository.UpdateEntityAsync(tradeBook);
            }

            return new CreateTradeReportByDbCommandResult();
        }
    }
}
