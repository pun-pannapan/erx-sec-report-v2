using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Commands
{
    public class TradeConfirmationEmailCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class TradeConfirmationEmailCommandHandler : IRequestHandler<TradeConfirmationEmailCommand, bool>
    {
        private readonly IMySqlRepository _mySqlRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IPdfConverter _pdfConverter;
        private readonly IEmailService _emailService;
        private readonly ISecConfiguration _secConfiguration;
        private readonly IConfiguration _configuration;

        public TradeConfirmationEmailCommandHandler(
            IMySqlRepository mySqlRepository,
            IExchangeRepository<Investor> investorRepository,
            IDateTimeProvider dateTimeProvider,
            IPdfConverter pdfConverter,
            IEmailService emailService,
            ISecConfiguration secConfiguration,
            IConfiguration configuration)
        {
            _mySqlRepository = mySqlRepository;
            _investorRepository = investorRepository;
            _dateTimeProvider = dateTimeProvider;
            _pdfConverter = pdfConverter;
            _emailService = emailService;
            _secConfiguration = secConfiguration;
            _configuration = configuration;
        }

        public async Task<bool> Handle(TradeConfirmationEmailCommand request, CancellationToken cancellationToken)
        {
            var fromDate = _dateTimeProvider.Parse(request.DateTime);
            var toDate = fromDate.AddDays(1);
            var tradeConfirms = await _mySqlRepository.GetDailyTradeConfirmationAsync(fromDate.AddHours(-7), toDate.AddHours(-7));
            var investorTrades = tradeConfirms.GroupBy(e => e.Username).ToList();
            var ids = investorTrades.Select(e => e.Key).Distinct().ToList();
            var investors = (await _investorRepository.QueryAsync(e => ids.Any(f => f == e.OktaId))).ToList();
            var result = new
            {
                Success = new List<dynamic>(),
                Failed = new List<dynamic>()
            };

            foreach (var investorTrade in investorTrades)
            {
                var investor = investors.FirstOrDefault(e => e.OktaId == investorTrade.Key);
                if (investor is null)
                {
                    result.Failed.Add(new
                    {
                        OktaId = investorTrade.Key,
                        Reason = "Investor not found"
                    });
                    continue;
                }

                var email = investor.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address
                            ?? investor.EmailAddresses.FirstOrDefault()?.Address;
                if (string.IsNullOrWhiteSpace(email))
                {
                    result.Failed.Add(new
                    {
                        OktaId = investorTrade.Key,
                        Reason = "Email was not found"
                    });
                    continue;
                }

                var password = investor.MobilePhone?.Text
                    .Trim()
                    .Replace(" ", string.Empty)
                    .Replace("-", string.Empty)[^6..];

                if (string.IsNullOrWhiteSpace(password))
                {
                    result.Failed.Add(new
                    {
                        OktaId = investorTrade.Key,
                        Reason = "Mobile phone was not found"
                    });
                    continue;
                }

                var trades = investorTrade.OrderBy(e => e.TradeDateTimeUtc).ToList();
                var records =
                    (from t in trades
                     let feeVat = ((t.Fee * 7) / 107)
                     let feeExcludeVat = t.Fee - feeVat
                     let net = t.Side == Side.Buy ? t.Total + t.Fee : t.Total - t.Fee
                     select new
                     {
                         dateTime = t.TradeDateTimeUtc.AddHours(7),
                         token = t.Symbol1,
                         side = t.Side,
                         contract = t.ExecutionId,
                         quantity = t.Quantity,
                         price = t.Price,
                         amount = t.Total,
                         fees = feeExcludeVat,
                         vat = feeVat,
                         net = net
                     }).ToList();

                var totalBuyAmount = records.Where(e => e.side == Side.Buy).Sum(e => e.net);
                var totalSellAmount = records.Where(e => e.side == Side.Sell).Sum(e => e.net);
                var data = new
                {
                    documentNo = fromDate.ToString("yyyyMMdd-") + Guid.NewGuid().ToString("N")[..5].ToUpperInvariant(),
                    reportDate = fromDate.ToString("yyyy-MM-dd"),
                    fullName = investor.IsCorporate ? investor.CorporateNameEn : investor.FullName,
                    accountNo = investor.Id,
                    records = records.Select(e => new
                    {
                        dateTime = e.dateTime.ToString("yyyy/MM/dd HH:mm"),
                        token = e.token,
                        side = e.side.ToString(),
                        contract = e.contract,
                        quantity = Math.Round(e.quantity, 2, MidpointRounding.ToZero).ToString("N"),
                        price = Math.Round(e.price, 2, MidpointRounding.ToZero).ToString("N"),
                        amount = Math.Round(e.amount, 2, MidpointRounding.ToZero).ToString("N"),
                        fees = Math.Round(e.fees, 2, MidpointRounding.ToZero).ToString("N"),
                        vat = Math.Round(e.vat, 2, MidpointRounding.ToZero).ToString("N"),
                        net = Math.Round(e.net, 2, MidpointRounding.ToZero).ToString("N")
                    }),
                    totalFee = Math.Round(records.Sum(e => e.fees), 2, MidpointRounding.ToZero).ToString("N"),
                    totalVat = Math.Round(records.Sum(e => e.vat), 2, MidpointRounding.ToZero).ToString("N"),
                    totalBuyAmount = Math.Round(totalBuyAmount, 2, MidpointRounding.ToZero).ToString("N"),
                    totalSellAmount = Math.Round(totalSellAmount, 2, MidpointRounding.ToZero).ToString("N"),
                    payment = Math.Round(totalSellAmount - totalBuyAmount, 2, MidpointRounding.ToZero).ToString("N")
                };

                await using var stream = await _pdfConverter.GetPdfStreamAsync(_configuration["ReportTemplates:DailyTradeConfirmation"], data, password);
                if (stream is null)
                {
                    result.Failed.Add(new
                    {
                        OktaId = investorTrade.Key,
                        Reason = "Could not process PDF file"
                    });
                    continue;
                }

                var isSuccess = await _emailService.SendTradeConfirmationAsync(email, data.fullName, fromDate.ToString("yyyy-MM-dd"), stream);
                if (isSuccess)
                {
                    result.Success.Add(new
                    {
                        OktaId = investorTrade.Key,
                        Reason = "Success",
                        Trades = data.records.Count(),
                        CustomerCode = Uuid.Parse(investor.Id).ToGuid()
                    });
                    continue;
                }

                result.Failed.Add(new
                {
                    OktaId = investorTrade.Key,
                    Reason = "Could not send email"
                });
            }

            var resultEmails = await _secConfiguration.GetDailyTradeConfirmationResultListAsync();

            var sb = new StringBuilder("Daily Trade Confirmation Result:<br>");
            sb.Append($"Total: {investors.Count}<br>");
            sb.Append($"Success: {result.Success.Count}<br>");
            foreach (var x in result.Success)
            {
                sb.Append($"OktaId: {x.OktaId}, CustomerCode: {x.CustomerCode}, Trades: {x.Trades}<br>");
            }

            sb.Append($"<br>Failed:{result.Failed.Count}<br>");
            foreach (var x in result.Failed)
            {
                sb.Append($"OktaId: {x.OktaId}, Reason: {x.Reason}<br>");
            }

            await _emailService.SendEmailAsync("Daily confirmation email result", sb.ToString(), resultEmails.Select(e => e.Value).ToArray());

            return true;
        }
    }
}
