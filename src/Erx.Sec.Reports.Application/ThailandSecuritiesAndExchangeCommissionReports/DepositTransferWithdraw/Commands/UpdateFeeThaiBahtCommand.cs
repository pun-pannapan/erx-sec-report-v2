using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using MediatR;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Commands
{
    public class UpdateFeeThaiBahtCommand : IRequest
    {
        public string DateTime { get; set; }
    }

    internal class UpdateFeeThaiBahtCommandHandler : AsyncRequestHandler<UpdateFeeThaiBahtCommand>
    {
        private readonly ISecRepository<DtwReport> _secRepository;
        private readonly ISecRepository<DailyExchangeRate> _rateRepository;

        public UpdateFeeThaiBahtCommandHandler(ISecRepository<DtwReport> secRepository, ISecRepository<DailyExchangeRate> rateRepository)
        {
            _secRepository = secRepository;
            _rateRepository = rateRepository;
        }

        protected override async Task Handle(UpdateFeeThaiBahtCommand request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");
            var rateQuery = await _rateRepository.QueryDefinitionAsync(e => e.Where(f => f.ThaiDate == datetime.ToString("yyyyMMdd")), cancellationToken);
            var rates = rateQuery.ToList();
            var q = _secRepository.QueryDefinitionAsyncEnumerable(e => e.Where(f =>
                    f.SecReportDate == secReportDate &&
                    f.FeeAmount > 0 &&
                    f.FeeCurrency != "THB"),
                cancellationToken);

            var usdToThb = rates.FirstOrDefault(e => e.Id == "USDTHB");
            await foreach (var i in q.WithCancellation(cancellationToken))
            {
                foreach (var report in i)
                {
                    var rate = rates.FirstOrDefault(e => e.Id == $"{report.FeeCurrency}USD") ??
                               rates.FirstOrDefault(e => e.Id == $"{report.FeeCurrency}THB");
                    if (rate is null) continue;
                    var thbRate = rate.Symbol2 == "THB" ? rate.Rate : rate.Rate * (usdToThb?.Rate ?? 0);
                    report.FeeThaiBaht = report.FeeAmount * thbRate;
                    await _secRepository.UpdateEntityAsync(report);
                }
            }
        }
    }
}
