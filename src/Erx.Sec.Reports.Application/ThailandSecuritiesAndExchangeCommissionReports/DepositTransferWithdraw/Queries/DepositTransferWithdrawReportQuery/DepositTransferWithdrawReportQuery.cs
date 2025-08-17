using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.Models;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawReportQuery
{
    public class DepositTransferWithdrawReportQuery : IRequest<IEnumerable<DepositTransferWithdrawReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class DepositTransferWithdrawReportQueryHandler : IRequestHandler<DepositTransferWithdrawReportQuery, IEnumerable<DepositTransferWithdrawReportQueryResult>>
    {
        private readonly ISecRepository<DtwReport> _secRepository;
        private readonly IMapper _mapper;

        public DepositTransferWithdrawReportQueryHandler(ISecRepository<DtwReport> secRepository, IMapper mapper)
        {
            _secRepository = secRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DepositTransferWithdrawReportQueryResult>> Handle(DepositTransferWithdrawReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");

            Func<IOrderedQueryable<DtwReport>, IQueryable<DtwReport>> predicate =
                q => q.Where(f => f.SecReportDate == secReportDate);
            var reports = new List<DepositTransferWithdrawReportQueryResult>();
            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                reports.AddRange(items.Select(e => _mapper.Map<DepositTransferWithdrawReportQueryResult>(e)));
            }
            return reports;
        }
    }
}
