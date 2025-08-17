using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands
{
    public class MapInvestorDataCommand : IRequest<Domain.Models.CustomerData>
    {
        public Investor Investor { get; set; }
        public DateTime ReportDate { get; set; }
        public bool IsUpdate { get; set; }
    }

    internal class MapInvestorDataCommandHandler : IRequestHandler<MapInvestorDataCommand, Domain.Models.CustomerData>
    {
        private readonly ISecMapper _secMapper;
        private readonly SecOptions _secOptions;
        private readonly IDateTimeProvider _dateTimeProvider;

        public MapInvestorDataCommandHandler(ISecMapper secMapper, IOptions<SecOptions> secOptions, IDateTimeProvider dateTimeProvider)
        {
            _secMapper = secMapper;
            _dateTimeProvider = dateTimeProvider;
            _secOptions = secOptions.Value;
        }

        public async Task<Domain.Models.CustomerData> Handle(MapInvestorDataCommand request, CancellationToken cancellationToken)
        {
            var customerCode = Uuid.TryParse(request.Investor.Id, out var id) ? id.ToGuid().ToString("N") : null;
            var data = new Domain.Models.CustomerData();
            var secReportDate = new DateTime(request.ReportDate.Year, request.ReportDate.Month, 1)
                .AddMonths(1)
                .AddDays(-1);
            var bankAccount = request.Investor.BankAccounts?.FirstOrDefault(e => e.IsPrimary);
            var bankBranchShortName = bankAccount is null ? null : await _secMapper.GetBankShortNameAsync(bankAccount.BankCode);
            data.Id = Uuid.NewUuid().ToString();
            data.LicenseNumber = _secOptions.LicenseNumber;
            data.DbdNumber = _secOptions.DbdNumber;
            data.ReportDate = request.ReportDate;
            data.SecReportDate = secReportDate.ToString("yyyyMMdd");
            data.IsUpdate = request.IsUpdate;
            data.CustomerCode = string.IsNullOrWhiteSpace(customerCode) ? "N/A" : customerCode;
            data.OpeningAccountDate = request.Investor.AccountOpenedDate.GetValueOrDefault().AddHours(7).DateTime;
            data.CustomerIdCard = new List<string>
            {
                _secMapper.GetThailandIdCardNumber(request.Investor.ThailandIdCard?.Front)
                ?? _secMapper.GetPassportIdNumber(request.Investor.Passport)
                ?? request.Investor.CorporateTaxId
            };
            data.CustomerType = _secMapper.GetCustomerType(request.Investor.InvestorType);
            data.Title = _secMapper.GetNamePrefix(request.Investor.NamePrefix);
            data.FirstNameEn = request.Investor.GivenName?.Trim();
            data.FirstNameTh = string.IsNullOrWhiteSpace(request.Investor.ThailandIdCardName) ? null : request.Investor.ThailandIdCardName.Trim();
            data.MiddleNameEn = request.Investor.AdditionalName?.Trim();
            data.LastNameEn = request.Investor.FamilyName?.Trim() ?? request.Investor.CorporateNameEn;
            data.LastNameTh = request.Investor.ThailandIdCardLastName?.Trim() ?? request.Investor.CorporateNameTh;
            data.IsThaiNationality = request.Investor.Nationality == "Thailand";
            data.Nationality = await _secMapper.GetNationalityAsync(request.Investor.Nationality);
            // todo: change to current address
            data.Country = await _secMapper.GetCountryCodeAsync(request.Investor.ResidenceCountry?.CountryCode);
            data.DateOfBirth = request.Investor.DateOfBirth.GetValueOrDefault().DateTime;
            data.ContactEmailAddress = request.Investor.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address.Trim();
            data.BankAccountNumber = bankAccount?.AccountNumber;
            data.BankBranchCode = bankAccount?.BankBranchCode;
            data.BankShortName = bankBranchShortName;
            data.Investor = request.Investor;
            data.CreateDateTime = _dateTimeProvider.UtcNow;
            return data;
        }
    }
}
