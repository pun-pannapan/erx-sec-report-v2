using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingReportQuery
{
    public class CustomerOutstandingReportQuery : IRequest<IEnumerable<CustomerOutstandingReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class CustomerOutstandingReportQueryHandler : IRequestHandler<CustomerOutstandingReportQuery, IEnumerable<CustomerOutstandingReportQueryResult>>
    {
        private readonly ISecRepository<Domain.Models.CustomerOutstanding> _secRepository;
        private readonly IMapper _mapper;

        public CustomerOutstandingReportQueryHandler(ISecRepository<Domain.Models.CustomerOutstanding> secRepository, IMapper mapper)
        {
            _secRepository = secRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerOutstandingReportQueryResult>> Handle(CustomerOutstandingReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");

            Func<IOrderedQueryable<Domain.Models.CustomerOutstanding>, IQueryable<Domain.Models.CustomerOutstanding>> predicate =
                q => q.Where(f => f.SecReportDate == secReportDate);
            var reports = new List<CustomerOutstandingReportQueryResult>();
            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                reports.AddRange(items.Select(e => _mapper.Map<CustomerOutstandingReportQueryResult>(e)));
            }
            return reports;
        }
    }
}
