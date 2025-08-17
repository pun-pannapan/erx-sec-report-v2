using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryCsvQuery
{
    public class DepositHistoryCsvQuery : OktaHttpContextRequest, IRequest<DepositHistoryCsvQueryResult>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string Status { get; set; }
    }

    internal class DepositHistoryCsvQueryHandler : IRequestHandler<DepositHistoryCsvQuery, DepositHistoryCsvQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ICsvService _csvService;
        private readonly IFormatter _formatter;

        public DepositHistoryCsvQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            ICsvService csvService,
            IFormatter formatter)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _csvService = csvService;
            _formatter = formatter;
        }

        public async Task<DepositHistoryCsvQueryResult> Handle(DepositHistoryCsvQuery request, CancellationToken cancellationToken)
        {
            var products = await _mySqlRepository.GetProductsAsync();
            var product = products.FirstOrDefault(e => e.Id == request.ProductId);
            var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var accountId = ids[request.OktaId];
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7).AddDays(1);
            var records = string.IsNullOrWhiteSpace(request.Status)
                ? await _mySqlRepository.GetDepositHistoryAsync(accountId,
                    fromDateTime, toDateTime, assetId: product?.Id)
                : await _mySqlRepository.GetDepositHistoryAsync(accountId,
                    fromDateTime, toDateTime, assetId: product?.Id,
                    statuses: Enum.Parse<DepositTicketStatus>(request.Status, true));
            var csvRecords =
                from r in records.Tickets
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
                    DateTime = _dateTimeProvider.ConvertTimestampToThaiDateTime(r.LastUpdateTimeStampTick),
                    Reference = code,
                    SourceWalletAddress = r.DepositInfoObject?.FromAddress
                };

            return new DepositHistoryCsvQueryResult
            {
                Bytes = await _csvService.CreateCsvAsync(",", csvRecords, cancellationToken),
                ContentType = "plain/csv",
                FileName = $"DepositHistory-{_dateTimeProvider.ThaiTime:yyyyMMddHHmmss}.csv"
            };
        }
    }
}
