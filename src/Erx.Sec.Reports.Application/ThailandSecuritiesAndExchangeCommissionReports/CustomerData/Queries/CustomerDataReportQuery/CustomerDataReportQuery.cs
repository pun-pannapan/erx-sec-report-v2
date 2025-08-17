using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataReportQuery
{
    public class CustomerDataReportQuery : IRequest<IEnumerable<CustomerDataReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class CustomerDataQueryHandler : IRequestHandler<CustomerDataReportQuery, IEnumerable<CustomerDataReportQueryResult>>
    {
        private readonly ISecRepository<Domain.Models.CustomerData> _secRepository;
        private readonly IMapper _mapper;

        public CustomerDataQueryHandler(
            ISecRepository<Domain.Models.CustomerData> secRepository, IMapper mapper)
        {
            _secRepository = secRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerDataReportQueryResult>> Handle(CustomerDataReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");

            Func<IOrderedQueryable<Domain.Models.CustomerData>, IQueryable<Domain.Models.CustomerData>> predicate =
                q => q.Where(f => f.SecReportDate == secReportDate);
            var reports = new List<CustomerDataReportQueryResult>();
            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                reports.AddRange(items.Select(e => _mapper.Map<CustomerDataReportQueryResult>(e)));
            }
            return reports;
        }
    }
}
