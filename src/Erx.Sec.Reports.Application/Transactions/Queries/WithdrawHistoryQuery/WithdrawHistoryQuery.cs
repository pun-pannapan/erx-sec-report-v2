using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryQuery
{
    public class WithdrawHistoryQuery : OktaHttpContextRequest, IPaginationRequest, IRequest<WithdrawHistoryQueryResult>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string Status { get; set; }
    }

    internal class WithdrawHistoryQueryHandler : IRequestHandler<WithdrawHistoryQuery, WithdrawHistoryQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IJsonSerializer _serializer;
        private readonly ISecRepository<DailyExchangeRate> _rateRepository;
        private readonly IFormatter _formatter;

        public WithdrawHistoryQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            IJsonSerializer serializer,
            ISecRepository<DailyExchangeRate> rateRepository,
            IFormatter formatter)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _serializer = serializer;
            _rateRepository = rateRepository;
            _formatter = formatter;
        }

        public async Task<WithdrawHistoryQueryResult> Handle(WithdrawHistoryQuery request, CancellationToken cancellationToken)
        {
            var products = await _mySqlRepository.GetProductsAsync();
            var product = products.FirstOrDefault(e => e.Id == request.ProductId);
            var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var accountId = ids[request.OktaId];
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7).AddDays(1);
            var fromRecords = (request.Page - 1) * request.PageSize;
            var records = string.IsNullOrWhiteSpace(request.Status)
                ? await _mySqlRepository.GetWithdrawHistoryAsync(accountId,
                    fromDateTime, toDateTime, request.PageSize, fromRecords, product?.Id)
                : await _mySqlRepository.GetWithdrawHistoryAsync(accountId,
                    fromDateTime, toDateTime, request.PageSize, fromRecords, product?.Id, statuses: Enum.Parse<WithdrawTicketStatus>(request.Status, true));
            var date = _dateTimeProvider.ThaiTime.AddDays(-1).ToString("yyyyMMdd");
            var ratesQuery = await _rateRepository.QueryDefinitionAsync(e => e.Where(f => f.ThaiDate == date), cancellationToken);
            var rates = ratesQuery.Where(e => e.Symbol2 == "THB").ToDictionary(k => k.Symbol1, v => v.Rate);

            return new WithdrawHistoryQueryResult
            {
                CurrentPage = request.Page,
                TotalRecords = records.TotalRecords,
                TotalPages = (int)Math.Ceiling(records.TotalRecords / (decimal)request.PageSize),
                Data =
                    (from r in records.Tickets
                     let symbol = products.FirstOrDefault(e => e.Id == r.AssetId)?.Symbol ?? "N/A"
                     let code = r.RequestCode.IndexOf("-", StringComparison.Ordinal) > -1
                         ? r.RequestCode[..r.RequestCode.IndexOf("-", StringComparison.Ordinal)]
                         : r.RequestCode
                     let rate = symbol == "THB" ? 1 : rates.TryGetValue(symbol, out var v) ? v : (decimal?)null
                     select new WithdrawTransaction
                     {
                         Status = Enum.Parse<WithdrawTicketStatus>(r.Status, true),
                         TotalAmount = _formatter.Decimal(r.Amount) * -1,
                         TotalAmountUnit = symbol,
                         Asset = symbol,
                         DateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(r.LastUpdateTimestampTick),
                         Reference = code,
                         RequestCode = r.RequestCode,
                         Fee = _formatter.Decimal(r.FeeAmt),
                         FeeUnit = symbol,
                         FeeThaiBaht = rate.HasValue ? _formatter.Decimal(r.FeeAmt * rate.Value) : null,
                         ToAddress = _serializer.TryDeserialize<WithdrawTransactionDetail>(r.WithdrawTransactionDetails, out var d)
                            ? d.ExternalAddress
                            : null
                     }).ToList()
            };
        }
    }
}
