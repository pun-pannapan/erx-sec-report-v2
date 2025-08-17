using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class CreatePartiallyCanceledOrdersCommand : IRequest<List<Domain.Models.OrderBook>>
    {
        public Investor Investor { get; set; }
        public OrderState OrderState { get; set; }
    }

    internal class CreatePartiallyCanceledOrdersCommandHandler : IRequestHandler<CreatePartiallyCanceledOrdersCommand, List<Domain.Models.OrderBook>>
    {
        private readonly IMediator _mediator;

        public CreatePartiallyCanceledOrdersCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<List<Domain.Models.OrderBook>> Handle(CreatePartiallyCanceledOrdersCommand request, CancellationToken cancellationToken)
        {
            var orders = new List<Domain.Models.OrderBook>();

            var cancelledOrderBook = await _mediator.Send(new GenerateOrderBookCommand
            {
                Investor = request.Investor,
                OrderState = request.OrderState
            }, cancellationToken);
            cancelledOrderBook.OrderStatus = "31";
            cancelledOrderBook.Quantity = request.OrderState.OrigQuantity;
            orders.Add(cancelledOrderBook);
            return orders;
        }
    }
}
