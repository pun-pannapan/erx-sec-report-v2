using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class CreateSystemRejectedOrdersCommand : IRequest<List<Domain.Models.OrderBook>>
    {
        public Investor Investor { get; set; }
        public OrderState OrderState { get; set; }
    }

    internal class CreateSystemRejectedOrdersCommandHandler : IRequestHandler<CreateSystemRejectedOrdersCommand, List<Domain.Models.OrderBook>>
    {
        private readonly ISecRepository<Domain.Models.OrderBook> _secRepository;
        private readonly IMediator _mediator;

        public CreateSystemRejectedOrdersCommandHandler(ISecRepository<Domain.Models.OrderBook> secRepository, IMediator mediator)
        {
            _secRepository = secRepository;
            _mediator = mediator;
        }

        public async Task<List<Domain.Models.OrderBook>> Handle(CreateSystemRejectedOrdersCommand request, CancellationToken cancellationToken)
        {
            var orders = new List<Domain.Models.OrderBook>();
            var query = await _secRepository
                .QueryDefinitionAsync(e => e.Where(f => f.OrderState.OrderId == request.OrderState.OrderId && f.OrderStatus == "10"), cancellationToken)
                .ConfigureAwait(false);

            if (!query.Any())
            {
                var orderBook = await _mediator.Send(new GenerateOrderBookCommand
                {
                    Investor = request.Investor,
                    OrderState = request.OrderState
                }, cancellationToken);
                orderBook.OrderStatus = "10";
                orders.Add(orderBook);
            }

            var cancelledOrderBook = await _mediator.Send(new GenerateOrderBookCommand
            {
                Investor = request.Investor,
                OrderState = request.OrderState
            }, cancellationToken);
            if (cancelledOrderBook.OrderStatus == "31")
            {
                cancelledOrderBook.Quantity = request.OrderState.OrigQuantity - request.OrderState.ExecutedQuantity;
            }
            orders.Add(cancelledOrderBook);
            return orders;
        }
    }
}
