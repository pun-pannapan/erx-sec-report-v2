using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.PipelineBehaviors;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models.Exchange;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Transactions.Queries.DepositHistoryPdfQuery
{
    public class DepositHistoryPdfQuery : OktaHttpContextRequest, IRequest<DepositHistoryPdfQueryResult>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public int ProductId { get; set; }
        public string Status { get; set; }
    }

    internal class DepositHistoryPdfQueryHandler : IRequestHandler<DepositHistoryPdfQuery, DepositHistoryPdfQueryResult>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IFormatter _formatter;
        private readonly IPdfConverter _pdfConverter;
        private readonly IConfiguration _configuration;
        private readonly IExchangeRepository<Investor> _exchangeRepository;

        public DepositHistoryPdfQueryHandler(
            IMySqlRepository mySqlRepository,
            IDateTimeProvider dateTimeProvider,
            IFormatter formatter,
            IPdfConverter pdfConverter,
            IConfiguration configuration,
            IExchangeRepository<Investor> exchangeRepository)
        {
            _mySqlRepository = mySqlRepository;
            _dateTimeProvider = dateTimeProvider;
            _formatter = formatter;
            _pdfConverter = pdfConverter;
            _configuration = configuration;
            _exchangeRepository = exchangeRepository;
        }

        public async Task<DepositHistoryPdfQueryResult> Handle(DepositHistoryPdfQuery request, CancellationToken cancellationToken)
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
                    fromDateTime, toDateTime, assetId: product?.Id, statuses: Enum.Parse<DepositTicketStatus>(request.Status, true));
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
                    select new
                    {
                        token = symbol,
                        dateTime = _dateTimeProvider.ConvertTimestampToThaiDateTime(r.LastUpdateTimeStampTick).ToString("yyyy-MM-dd HH:mm:ss"),
                        reference = code,
                        amount = $"{_formatter.Decimal(r.Amount)} {symbol}",
                        status = Enum.Parse<DepositTicketStatus>(r.Status, true),
                        sourceWalletAddress = r?.DepositInfoObject?.FromAddress
                    }
            };
            await using var stream = await _pdfConverter.GetPdfStreamAsync(_configuration["ReportTemplates:DepositHistory"], payload, headerUrl: _configuration["ReportTemplates:DepositHistoryHeader"]);
            await using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            return new DepositHistoryPdfQueryResult
            {
                ContentType = "application/pdf",
                FileName = $"DepositHistory-{_dateTimeProvider.ThaiTime:yyyyMMddHHmmss}.pdf",
                Bytes = memoryStream.ToArray()
            };
        }
    }
}
