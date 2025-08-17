using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletsReportQuery
{
    public class BusinessWalletsReportQuery : IRequest<IEnumerable<BusinessWalletsReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class BusinessWalletsReportsQueryHandler : IRequestHandler<BusinessWalletsReportQuery, IEnumerable<BusinessWalletsReportQueryResult>>
    {
        private readonly ISecRepository<Domain.Models.BusinessWallet> _secRepository;
        private readonly IMapper _mapper;

        public BusinessWalletsReportsQueryHandler(ISecRepository<Domain.Models.BusinessWallet> secRepository, IMapper mapper)
        {
            _secRepository = secRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BusinessWalletsReportQueryResult>> Handle(BusinessWalletsReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");

            Func<IOrderedQueryable<Domain.Models.BusinessWallet>, IQueryable<Domain.Models.BusinessWallet>> predicate =
                q => q.Where(f => f.SecReportDate == secReportDate);
            var reports = new List<BusinessWalletsReportQueryResult>();
            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                reports.AddRange(items.Select(e => _mapper.Map<BusinessWalletsReportQueryResult>(e)));
            }
            return reports;
        }
    }
}
