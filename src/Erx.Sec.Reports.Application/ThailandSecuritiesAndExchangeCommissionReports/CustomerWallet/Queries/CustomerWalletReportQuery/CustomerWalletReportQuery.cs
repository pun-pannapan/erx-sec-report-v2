using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Erx.Sec.Reports.Application.Interfaces;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletReportQuery
{
    public class CustomerWalletReportQuery : IRequest<IEnumerable<CustomerWalletReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class CustomerWalletReportQueryHandler : IRequestHandler<CustomerWalletReportQuery, IEnumerable<CustomerWalletReportQueryResult>>
    {
        private readonly ISecRepository<Domain.Models.CustomerWallet> _secRepository;
        private readonly IMapper _mapper;

        public CustomerWalletReportQueryHandler(ISecRepository<Domain.Models.CustomerWallet> secRepository, IMapper mapper)
        {
            _secRepository = secRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerWalletReportQueryResult>> Handle(CustomerWalletReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var secReportDate = datetime.ToString("yyyyMMdd");

            Func<IOrderedQueryable<Domain.Models.CustomerWallet>, IQueryable<Domain.Models.CustomerWallet>> predicate =
                q => q.Where(f => f.SecReportDate == secReportDate);
            var reports = new List<CustomerWalletReportQueryResult>();
            await foreach (var items in _secRepository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                reports.AddRange(items.Select(e => _mapper.Map<CustomerWalletReportQueryResult>(e)));
            }
            return reports;
        }
    }
}
