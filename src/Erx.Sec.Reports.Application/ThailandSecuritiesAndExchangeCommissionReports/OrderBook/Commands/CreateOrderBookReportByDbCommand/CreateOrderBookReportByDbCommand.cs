using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.GetOrderBookByDbQuery;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands.CreateOrderBookReportByDbCommand
{
    public class CreateOrderBookReportByDbCommand : IRequest<CreateOrderBookReportByDbCommandResult>
    {
        public string DateTime { get; set; }
    }

    internal class CreateOrderBookReportByDbCommandHandler : IRequestHandler<CreateOrderBookReportByDbCommand, CreateOrderBookReportByDbCommandResult>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly ISecRepository<Domain.Models.OrderBook> _secRepository;

        public CreateOrderBookReportByDbCommandHandler(
            IDateTimeProvider dateTimeProvider,
            IMediator mediator,
            ISecRepository<Domain.Models.OrderBook> secRepository)
        {
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
            _secRepository = secRepository;
        }

        public async Task<CreateOrderBookReportByDbCommandResult> Handle(CreateOrderBookReportByDbCommand request, CancellationToken cancellationToken)
        {
            var reportDate = _dateTimeProvider.Parse(request.DateTime);
            await RemoveCurrentOrderBooksAsync(reportDate, cancellationToken);

            var orderBooks = await _mediator.Send(new GetOrderBookByDbQuery
            {
                DateTime = request.DateTime
            }, cancellationToken);

            await _secRepository.CreateEntityAsync(orderBooks.OrderBooks.ToArray());

            return new CreateOrderBookReportByDbCommandResult();
        }

        private async Task RemoveCurrentOrderBooksAsync(DateTime datetime, CancellationToken cancellationToken)
        {
            var secReportDate = datetime.ToString("yyyyMMdd");
            var currentOrderBooks = await _secRepository.QueryDefinitionAsync(e => e.Where(f => f.SecReportDate == secReportDate), cancellationToken);
            foreach (var currentOrderBook in currentOrderBooks)
            {
                await _secRepository.DeleteAsync(currentOrderBook.Id, secReportDate);
            }
        }
    }
}
