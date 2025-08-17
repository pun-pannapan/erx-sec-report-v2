using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawReportQuery;
using MediatR;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawJsonReportQuery
{
    public class DepositTransferWithdrawJsonReportQuery : IRequest<IEnumerable<DepositTransferWithdrawJsonReportQueryResult>>
    {
        public string DateTime { get; set; }
    }

    internal class DepositTransferWithdrawJsonReportQueryHandler : IRequestHandler<DepositTransferWithdrawJsonReportQuery, IEnumerable<DepositTransferWithdrawJsonReportQueryResult>>
    {
        private readonly IMediator _mediator;
        private readonly IReportService _reportService;

        public DepositTransferWithdrawJsonReportQueryHandler(IMediator mediator, IReportService reportService)
        {
            _mediator = mediator;
            _reportService = reportService;
        }

        public async Task<IEnumerable<DepositTransferWithdrawJsonReportQueryResult>> Handle(DepositTransferWithdrawJsonReportQuery request, CancellationToken cancellationToken)
        {
            var datetime = DateTime.ParseExact(request.DateTime, "yyyy-MM-dd", null, DateTimeStyles.AssumeUniversal);
            var records = await _mediator.Send(new DepositTransferWithdrawReportQuery.DepositTransferWithdrawReportQuery
            {
                DateTime = datetime.ToString("yyyy-MM-dd")
            }, cancellationToken);

            var results = await _reportService.TransformAsync<DepositTransferWithdrawReportQueryResult, DepositTransferWithdrawJsonReportQueryResult>(records);
            return results;
        }
    }
}
