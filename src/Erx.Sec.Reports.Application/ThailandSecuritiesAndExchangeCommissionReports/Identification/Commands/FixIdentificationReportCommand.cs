using Erx.Sec.Reports.Application.Interfaces;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands
{
    public class FixIdentificationReportCommand : IRequest<bool>
    {
        public string DateTime { get; set; }
    }

    internal class FixIdentificationReportCommandHandler : IRequestHandler<FixIdentificationReportCommand, bool>
    {
        private readonly ISecRepository<Domain.Models.Identification> _secRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public FixIdentificationReportCommandHandler(ISecRepository<Domain.Models.Identification> secRepository, IDateTimeProvider dateTimeProvider)
        {
            _secRepository = secRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<bool> Handle(FixIdentificationReportCommand request, CancellationToken cancellationToken)
        {
            var fromDate = _dateTimeProvider.Parse(request.DateTime);
            var toDate = fromDate.AddMonths(1);
            var dt = toDate.AddDays(-1).ToString("yyyyMMdd");
            var report = _secRepository.QueryDefinitionAsyncEnumerable(e => e.Where(
                    f => f.ReportDate >= fromDate && f.ReportDate < toDate && f.SecReportDate != dt),
                cancellationToken);
            await foreach (var i in report.WithCancellation(cancellationToken))
            {
                foreach (var j in i)
                {
                    await _secRepository.DeleteAsync(j.Id, j.SecReportDate);
                    var reportDate = j.ReportDate!.Value;
                    var secReportDate = new DateTime(reportDate.Year, reportDate.Month, 1)
                        .AddMonths(1)
                        .AddDays(-1);

                    j.SecReportDate = secReportDate.ToString("yyyyMMdd");
                    await _secRepository.CreateEntityAsync(j);
                }
            }

            return default;
        }
    }
}
