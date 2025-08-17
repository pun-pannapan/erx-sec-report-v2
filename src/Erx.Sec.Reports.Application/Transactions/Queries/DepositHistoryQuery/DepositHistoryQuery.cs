using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryQuery
{
    public class DepositHistoryQuery : OktaHttpContextRequest, IPaginationRequest, IRequest<DepositHistoryQueryResult>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string Status { get; set; }
    }

    internal class DepositHistoryQueryHandler : IRequestHandler<DepositHistoryQuery, DepositHistoryQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IFormatter _formatter;

        public DepositHistoryQueryHandler(IMySqlRepository mySqlRepository, IDateTimeProvider dateTimeProvider, IFormatter formatter)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _formatter = formatter;
        }

        public async Task<DepositHistoryQueryResult> Handle(DepositHistoryQuery request, CancellationToken cancellationToken)
        {
            var products = await _mySqlRepository.GetProductsAsync();
            var product = products.FirstOrDefault(e => e.Id == request.ProductId);
            var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var accountId = ids[request.OktaId];
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7).AddDays(1);
            var fromRecords = (request.Page - 1) * request.PageSize;
            var records = string.IsNullOrWhiteSpace(request.Status)
                ? await _mySqlRepository.GetDepositHistoryAsync(accountId,
                    fromDateTime, toDateTime, request.PageSize, fromRecords, product?.Id)
                : await _mySqlRepository.GetDepositHistoryAsync(accountId,
                    fromDateTime, toDateTime, request.PageSize, fromRecords, product?.Id, statuses: Enum.Parse<DepositTicketStatus>(request.Status, true));

            return new DepositHistoryQueryResult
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
                     select new DepositTransaction
                     {
                         Status = Enum.Parse<DepositTicketStatus>(r.Status, true),
                         Amount = _formatter.Decimal(r.Amount),
                         AmountUnit = symbol,
                         Asset = symbol,
                         DateTime = _dateTimeProvider.ConvertTimestampToUtcDateTime(r.LastUpdateTimeStampTick),
                         Reference = code,
                         RequestCode = r.RequestCode,
                         SourceWalletAddress = r.DepositInfoObject?.FromAddress
                     }).ToList()
            };
        }
    }
}
