using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Commands
{
    public class ReconcileOrderCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class ReconcileOrderCommandHandler : IRequestHandler<ReconcileOrderCommand, bool>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly ISecRepository<Domain.Models.OrderBook> _secRepository;
        private readonly IEmailService _emailService;
        private readonly ISecConfiguration _configuration;

        public ReconcileOrderCommandHandler(
            IMySqlRepository mySqlRepository,
            IEmailService emailService,
            ISecRepository<Domain.Models.OrderBook> secRepository,
            ISecConfiguration configuration)
        {
            _mySqlRepository = mySqlRepository;
            _emailService = emailService;
            _secRepository = secRepository;
            _configuration = configuration;
        }

        public async Task<bool> Handle(ReconcileOrderCommand request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AdjustToUniversal);
            var datetimeUtc = datetime.AddHours(-7);
            var sqlOrders = (await _mySqlRepository.GetDailyOrdersAsync(datetimeUtc, datetimeUtc.AddDays(1))).ToList();
            var sqlOrderIds = sqlOrders.Select(e => e.OrderId).ToList();

            var secReportDate = datetime.ToString("yyyyMMdd");
            var query = await _secRepository.QueryDefinitionAsync(e => e.Where(
                    f => f.SecReportDate == secReportDate),
                cancellationToken);
            var secOrders = query.ToList();
            var secOrderIds = secOrders.Select(e => int.TryParse(e.OrderNo, out var result) ? result : 0).ToList();

            var matchedOrderIds = sqlOrderIds.Intersect(secOrderIds).ToList();
            var sqlUnmatchedIds = sqlOrderIds.Where(e => matchedOrderIds.All(f => f != e)).ToList();
            var secUnmatchedIds = secOrderIds.Where(e => matchedOrderIds.All(f => f != e)).ToList();

            var sb = new StringBuilder("SEC OrderBook Report:<br>");
            sb.Append($"MySQL Total: {sqlOrders.Count}<br>");
            sb.Append($"Report Total: {secOrders.Count}<br>");
            sb.Append($"Matched: {matchedOrderIds.Count}<br>");
            sb.Append($"MySQL Unmatched: {sqlUnmatchedIds.Count} - {string.Join(", ", sqlUnmatchedIds)}<br>");
            sb.Append($"Report Unmatched: {secUnmatchedIds.Count} - {string.Join(", ", secUnmatchedIds)}");

            var emails = await _configuration.GetDailyTradeConfirmationResultListAsync();
            await _emailService.SendEmailAsync("SEC OrderBook Report Result", sb.ToString(), emails.Select(e => e.Value).ToArray());

            return true;
        }
    }
}
