using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class CreateOrderBookCommand : IRequest
    {
        public OrderState OrderState { get; set; }
    }

    internal class CreateOrderBookCommandHandler : AsyncRequestHandler<CreateOrderBookCommand>
    {
        private readonly ISecMapper _secMapper;
        private readonly ISecRepository<Domain.Models.OrderBook> _secRepository;
        private readonly IMediator _mediator;
        private readonly ISecConfiguration _configuration;
        private readonly ILogger _logger;
        private readonly SecOptions _secOptions;

        public CreateOrderBookCommandHandler(
            ISecMapper secMapper,
            ISecRepository<Domain.Models.OrderBook> secRepository,
            IMediator mediator,
            ISecConfiguration configuration,
            ILogger logger,
            IOptions<SecOptions> secOptions)
        {
            _secMapper = secMapper;
            _secRepository = secRepository;
            _mediator = mediator;
            _configuration = configuration;
            _logger = logger;
            _secOptions = secOptions.Value;
        }

        protected override async Task Handle(CreateOrderBookCommand request, CancellationToken cancellationToken)
        {
            var sw = Stopwatch.StartNew();
            var excludedList = await _configuration.GetExcludedAccountIdsAsync();
            if (excludedList.Any(e => e.Value == request.OrderState.AccountId.ToString()))
            {
                _logger.Information("Account: {AccountId} is in excluded list", request.OrderState.AccountId);
                return;
            }

            var query = await _secRepository.QueryDefinitionAsync(e => e.Where(
                f => f.OrderState.OrderId == request.OrderState.OrderId &&
                     f.OrderState.StateChangedReason == request.OrderState.StateChangedReason),
                cancellationToken);
            if (query.Any())
            {
                _logger.Warning("Order: {OrderId} existed", request.OrderState.OrderId);
                return;
            }
            var investor = request.OrderState.AccountId == 0
                ? await _secMapper.GetRemarketerAccountAsync()
                : await _secMapper.GetInvestorByAccountIdAsync(request.OrderState.AccountId);
            if (investor is null) return;

            var orders = new List<Domain.Models.OrderBook>();
            sw.Stop();
            _logger.Information("Get investor in {Elapsed}", sw.Elapsed);

            sw.Restart();
            switch (request.OrderState.State)
            {
                // new order
                case State.Working when request.OrderState.StateChangedReason is ChangeReason.NewInputAccepted:
                // cancel all
                case State.Canceled when request.OrderState.StateChangedReason is ChangeReason.UserModified && request.OrderState.ExecutedQuantity == 0:
                    var order = await _mediator.Send(new GenerateOrderBookCommand
                    {
                        Investor = investor,
                        OrderState = request.OrderState
                    }, cancellationToken);
                    orders.Add(order);
                    break;
                // cancel partially
                case State.Canceled when request.OrderState.StateChangedReason is ChangeReason.UserModified:
                    orders = await _mediator.Send(new CreatePartiallyCanceledOrdersCommand
                    {
                        Investor = investor,
                        OrderState = request.OrderState
                    }, cancellationToken);
                    break;
                case State.Canceled when request.OrderState.StateChangedReason is
                    ChangeReason.SystemCanceled_BelowMinimum or
                    ChangeReason.SystemCanceled_MarginFailed or
                    ChangeReason.SystemCanceled_NoMoreMarket or
                    ChangeReason.SystemCanceled_PriceCollar or
                    ChangeReason.SystemCanceled_MarketHalted or
                    ChangeReason.Expired:
                case State.Rejected when request.OrderState.StateChangedReason is ChangeReason.NewInputRejected:
                    orders = await _mediator.Send(new CreateSystemRejectedOrdersCommand
                    {
                        Investor = investor,
                        OrderState = request.OrderState
                    }, cancellationToken);
                    break;
            }
            sw.Stop();
            _logger.Information("Mapped data in {Elapsed}", sw.Elapsed);

            sw.Restart();
            var task = request.OrderState.AccountId switch
            {
                0 when _secOptions.IsSaveRemarketerOrders => _secRepository.CreateEntityAsync(orders.ToArray()),
                0 => Task.CompletedTask,
                _ => _secRepository.CreateEntityAsync(orders.ToArray())
            };
            await task;
            sw.Stop();
            _logger.Information("Saved data in {Elapsed}", sw.Elapsed);
        }
    }
}
