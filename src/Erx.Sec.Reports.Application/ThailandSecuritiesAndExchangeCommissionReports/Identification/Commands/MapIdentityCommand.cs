using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands
{
    public class MapIdentityCommand : IRequest<Domain.Models.Identification>
    {
        public Investor Investor { get; set; }
        public DateTime ReportDate { get; set; }
        public bool IsUpdate { get; set; }
    }

    internal class MapIdentityCommandHandler : IRequestHandler<MapIdentityCommand, Domain.Models.Identification>
    {
        private readonly ISecMapper _secMapper;
        private readonly SecOptions _secOptions;

        public MapIdentityCommandHandler(ISecMapper secMapper, IOptions<SecOptions> secOptions)
        {
            _secMapper = secMapper;
            _secOptions = secOptions.Value;
        }

        public async Task<Domain.Models.Identification> Handle(MapIdentityCommand request, CancellationToken cancellationToken)
        {
            var customerCode = Uuid.TryParse(request.Investor.Id, out var id) ? id.ToGuid().ToString("N") : null;
            var data = new Domain.Models.Identification();
            var secReportDate = new DateTime(request.ReportDate.Year, request.ReportDate.Month, 1)
                .AddMonths(1)
                .AddDays(-1);

            data.Id = Guid.NewGuid().ToString("N");
            data.LicenseNumber = _secOptions.LicenseNumber;
            data.DbdNumber = _secOptions.DbdNumber;
            data.ReportDate = request.ReportDate;
            data.SecReportDate = secReportDate.ToString("yyyyMMdd");
            data.IsUpdate = request.IsUpdate;
            data.CustomerType = _secMapper.GetCustomerType(request.Investor.InvestorType);
            data.CustomerCode = string.IsNullOrWhiteSpace(customerCode) ? "N/A" : customerCode;
            data.OpeningAccountDate = request.Investor.AccountOpenedDate.GetValueOrDefault().AddHours(7).DateTime;
            data.CustomerStatus = _secMapper.GetCustomerStatus(request.Investor.CustomerStatus);
            data.IsThaiNationality = request.Investor.Nationality == "Thailand";
            data.Nationality = await _secMapper.GetNationalityAsync(request.Investor.Nationality);
            // todo: change to current address
            data.Country = await _secMapper.GetCountryCodeAsync(request.Investor.ResidenceCountry?.CountryName);
            data.BirthYear = request.Investor.DateOfBirth.GetValueOrDefault().DateTime;
            data.EducationLevel = _secMapper.GetEducationLevel(request.Investor.Education);
            data.Occupation = _secMapper.GetOccupation(request.Investor.Occupation);
            data.OccupationDetail = request.Investor.OccupationDescription?.Trim();
            data.BusinessType = _secMapper.GetBusinessType(request.Investor.BusinessType);
            data.BusinessTypeDetail = request.Investor.BusinessTypeDescription?.Trim();
            data.ContactWorkplace = string.IsNullOrWhiteSpace(request.Investor.CompanyName)
                ? request.Investor.CorporateNameEn?.Trim()
                : request.Investor.CompanyName?.Trim();
            data.ContactAddressRoad = _secMapper.GetBusinessAddress(request.Investor.BusinessAddress);
            data.ContactAddressSubDistrict = await _secMapper.GetLocationAsync(
                request.Investor.BusinessAddress, request.Investor.BusinessAddress?.Subregion?.Trim()) ?? request.Investor.BusinessAddress?.FormattedAddress;
            data.ContactAddressDistrict = await _secMapper.GetLocationAsync(
                request.Investor.BusinessAddress, request.Investor.BusinessAddress?.City?.Trim()) ?? request.Investor.BusinessAddress?.FormattedAddress;
            data.ContactAddressProvince = await _secMapper.GetLocationAsync(
                request.Investor.BusinessAddress, request.Investor.BusinessAddress?.Region?.Trim()) ?? request.Investor.BusinessAddress?.FormattedAddress;
            data.ContactAddressCountry = await _secMapper.GetCountryCodeAsync(request.Investor.BusinessAddress?.Country?.CountryCode);
            data.ContactEmailAddress = request.Investor.EmailAddresses?.FirstOrDefault(e => e.IsPrimary)?.Address?.Trim() ?? "N/A";
            data.ContactPhoneNumber = request.Investor.MobilePhone?.Text.Replace(" ", string.Empty).Replace("+", string.Empty).Replace("-", string.Empty).Trim();
            data.SuitabilityTestScore = _secMapper.GetSuitabilityScore(request.Investor.SuitabilityTest?.Score);
            data.SuitabilityTestDate = request.Investor.SubmitConfirmedDateTime?.AddHours(7).DateTime
                                       ?? request.Investor.AccountOpenedDate?.AddHours(7).DateTime
                                           ?? DateTime.MinValue;
            data.OpeningServiceLocationProvince = "0103800001";
            data.OpeningServiceLocationCountry = await _secMapper.GetCountryCodeAsync("Thailand");

            data.NationalIdAddressCountry = await _secMapper.GetCountryCodeAsync(request.Investor.Nationality);

            if (request.Investor.IsCorporate && request.Investor.OtherAddress is not null)
            {
                data.NationalIdAddressSubDistrict = await _secMapper.GetLocationAsync(
                    request.Investor.OtherAddress, request.Investor.OtherAddress.Subregion?.Trim());
                data.NationalIdAddressDistrict = await _secMapper.GetLocationAsync(
                    request.Investor.OtherAddress, request.Investor.OtherAddress.City?.Trim());
                data.NationalIdAddressProvince = await _secMapper.GetLocationAsync(
                    request.Investor.OtherAddress, request.Investor.OtherAddress.Region?.Trim());
            }
            else if (!string.IsNullOrWhiteSpace(request.Investor.Nationality) && request.Investor.Nationality.Equals("Thailand", StringComparison.InvariantCultureIgnoreCase))
            {
                if (request.Investor.ThailandIdCard is not null)
                {
                    data.NationalIdAddressSubDistrict = request.Investor.ThailandIdCard.Front.AddressTh is null
                        ? await _secMapper.GetLocationAsync(request.Investor.OtherAddress)
                        : await _secMapper.GetLocationAsync(request.Investor.ThailandIdCard.Front.AddressTh);
                    data.NationalIdAddressDistrict = request.Investor.ThailandIdCard.Front.AddressTh is null
                        ? await _secMapper.GetLocationAsync(request.Investor.OtherAddress)
                        : await _secMapper.GetLocationAsync(request.Investor.ThailandIdCard.Front.AddressTh);
                    data.NationalIdAddressProvince = request.Investor.ThailandIdCard.Front.AddressTh is null
                        ? await _secMapper.GetLocationAsync(request.Investor.OtherAddress)
                        : await _secMapper.GetLocationAsync(request.Investor.ThailandIdCard.Front.AddressTh);
                }
                else
                {
                    data.NationalIdAddressSubDistrict = "N/A";
                    data.NationalIdAddressDistrict = "N/A";
                    data.NationalIdAddressProvince = "N/A";
                }
            }
            else
            {
                data.NationalIdAddressSubDistrict = request.Investor?.OtherAddress?.FormattedAddress;
                data.NationalIdAddressDistrict = request.Investor?.OtherAddress?.FormattedAddress;
                data.NationalIdAddressProvince = request.Investor?.OtherAddress?.FormattedAddress;
            }

            data.Investor = request.Investor;
            return data;
        }
    }
}
