using Erx.Sec.Reports.Application.DataTransferObjects;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.WithdrawHistoryPdfQuery
{
    public class WithdrawHistoryPdfQuery : OktaHttpContextRequest, IRequest<WithdrawHistoryPdfQueryResult>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string Status { get; set; }
    }

    internal class WithdrawHistoryPdfQueryHandler : IRequestHandler<WithdrawHistoryPdfQuery, WithdrawHistoryPdfQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IFormatter _formatter;
        private readonly IJsonSerializer _serializer;
        private readonly ISecRepository<DailyExchangeRate> _rateRepository;
        private readonly IConfiguration _configuration;
        private readonly IExchangeRepository<Investor> _exchangeRepository;
        private readonly IPdfConverter _pdfConverter;

        public WithdrawHistoryPdfQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            IFormatter formatter,
            IJsonSerializer serializer,
            ISecRepository<DailyExchangeRate> rateRepository,
            IConfiguration configuration,
            IExchangeRepository<Investor> exchangeRepository,
            IPdfConverter pdfConverter)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _formatter = formatter;
            _serializer = serializer;
            _rateRepository = rateRepository;
            _configuration = configuration;
            _exchangeRepository = exchangeRepository;
            _pdfConverter = pdfConverter;
        }

        public async Task<WithdrawHistoryPdfQueryResult> Handle(WithdrawHistoryPdfQuery request, CancellationToken cancellationToken)
        {
            var products = await _mySqlRepository.GetProductsAsync();
            var product = products.FirstOrDefault(e => e.Id == request.ProductId);
            var ids = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            var accountId = ids[request.OktaId];
            var fromDateTime = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var toDateTime = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7).AddDays(1);
            var records = string.IsNullOrWhiteSpace(request.Status)
                ? await _mySqlRepository.GetWithdrawHistoryAsync(accountId,
                    fromDateTime, toDateTime, assetId: product?.Id)
                : await _mySqlRepository.GetWithdrawHistoryAsync(accountId,
                    fromDateTime, toDateTime, assetId: product?.Id, statuses: Enum.Parse<WithdrawTicketStatus>(request.Status, true));
            var date = _dateTimeProvider.ThaiTime.AddDays(-1).ToString("yyyyMMdd");
            var ratesQuery = await _rateRepository.QueryDefinitionAsync(e => e.Where(f => f.ThaiDate == date), cancellationToken);
            var rates = ratesQuery.Where(e => e.Symbol2 == "THB").ToDictionary(k => k.Symbol1, v => v.Rate);
            var investor = await _exchangeRepository.GetEntityByIdAsync(request.InvestorId);
            var payload = new
            {
                investorId = investor.Id,
                fullName = investor.IsCorporate ? investor.CorporateNameEn : investor.FullName,
                fromDate = request.FromDateTime,
                toDate = request.ToDateTime,
                records =
                    from r in records.Tickets
                    let symbol = products.FirstOrDefault(e => e.Id == r.AssetId)?.Symbol ?? "N/A"
                    let code = r.RequestCode.IndexOf("-", StringComparison.Ordinal) > -1
                        ? r.RequestCode[..r.RequestCode.IndexOf("-", StringComparison.Ordinal)]
                        : r.RequestCode
                    let rate = symbol == "THB" ? 1 : rates.TryGetValue(symbol, out var v) ? v : (decimal?)null
                    select new
                    {
                        Token = symbol,
                        DateTime = _dateTimeProvider.ConvertTimestampToThaiDateTime(r.LastUpdateTimestampTick).ToString("yyyy-MM-dd HH:mm:ss"),
                        Reference = code,
                        Amount = $"{_formatter.Decimal(r.Amount) * -1} {symbol}",
                        Status = Enum.Parse<WithdrawTicketStatus>(r.Status, true),
                        FeeToken = $"{_formatter.Decimal(r.FeeAmt)} {symbol}",
                        FeeThaiBaht = rate.HasValue ? _formatter.Decimal(r.FeeAmt * rate.Value).ToString(CultureInfo.InvariantCulture) : null,
                        ToAddress = _serializer.TryDeserialize<WithdrawTransactionDetail>(r.WithdrawTransactionDetails, out var d)
                            ? d.ExternalAddress
                            : null
                    }
            };

            await using var stream = await _pdfConverter.GetPdfStreamAsync(_configuration["ReportTemplates:WithdrawHistory"], payload, headerUrl: _configuration["ReportTemplates:WithdrawHistoryHeader"]);
            await using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            return new WithdrawHistoryPdfQueryResult
            {
                ContentType = "application/pdf",
                FileName = $"WithdrawHistory-{_dateTimeProvider.ThaiTime:yyyyMMddHHmmss}.pdf",
                Bytes = memoryStream.ToArray()
            };
        }
    }
}
