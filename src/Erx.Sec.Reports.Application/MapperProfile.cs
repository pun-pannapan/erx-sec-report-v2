using AutoMapper;
using Erx.Sec.Reports.Application.Configuration.Queries.GetConfigurationQuery;
using Erx.Sec.Reports.Application.ExchangeRates.Queries.FiatExchangeRateQuery;
using Erx.Sec.Reports.Application.ExchangeRates.Queries.TokenExchangeRateQuery;
using Erx.Sec.Reports.Application.Sec.Queries.GetFailedLogQuery;
using Erx.Sec.Reports.Application.Sec.Queries.GetUploadStatusQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.BusinessWallet.Queries.BusinessWalletsReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Queries.CustomerDataReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Queries.CustomerOutstandingReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Queries.CustomerWalletReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.DepositTransferWithdraw.Queries.DepositTransferWithdrawReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Queries.IdentificationReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.OrderBook.Queries.OrderBookReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookFileReportQuery;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.TradeBook.Queries.TradeBookReportQuery;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Models;

namespace Erx.Sec.Reports.Application
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<BusinessWallet, BusinessWalletsReportQueryResult>();
            CreateMap<BusinessWalletsReportQueryResult, BusinessWalletsReportOverrideQueryResult>();
            CreateMap<BusinessWallet, BusinessWalletsReportOverrideQueryResult>();

            CreateMap<CustomerData, CustomerDataReportQueryResult>();
            CreateMap<CustomerDataReportQueryResult, CustomerDataJsonReportOverrideQueryResult>();
            CreateMap<CustomerData, CustomerDataJsonReportOverrideQueryResult>();

            CreateMap<CustomerOutstanding, CustomerOutstandingReportQueryResult>();
            CreateMap<CustomerOutstandingReportQueryResult, CustomerOutstandingReportOverrideQueryResult>();
            CreateMap<CustomerOutstanding, CustomerOutstandingReportOverrideQueryResult>();

            CreateMap<CustomerWallet, CustomerWalletReportQueryResult>();
            CreateMap<CustomerWalletReportQueryResult, CustomerWalletReportOverrideQueryResult>();
            CreateMap<CustomerWallet, CustomerWalletReportOverrideQueryResult>();

            CreateMap<DtwReport, DepositTransferWithdrawReportQueryResult>();
            CreateMap<DepositTransferWithdrawReportQueryResult, DepositTransferWithdrawReportOverrideQueryResult>();
            CreateMap<DtwReport, DepositTransferWithdrawReportOverrideQueryResult>();

            CreateMap<Identification, IdentificationReportQueryResult>();
            CreateMap<IdentificationReportQueryResult, IdentificationReportOverrideQueryResult>();
            CreateMap<Identification, IdentificationReportOverrideQueryResult>();

            CreateMap<OrderBook, OrderBookReportQueryResult>();
            CreateMap<OrderBookReportQueryResult, OrderBookReportOverrideQueryResult>();
            CreateMap<OrderBook, OrderBookReportOverrideQueryResult>();

            CreateMap<TradeBook, TradeBookReportQueryResult>();
            CreateMap<TradeBookReportQueryResult, TradeBookReportOverrideQueryResult>();
            CreateMap<TradeBook, TradeBookReportOverrideQueryResult>();

            CreateMap<DailyExchangeRate, FiatExchangeRateQueryResult>();

            CreateMap<DailyExchangeRate, TokenExchangeRateQueryResult>();

            CreateMap<Domain.Models.Configuration, ConfigurationQueryResult>();

            CreateMap<SecUploadStatus, GetUploadStatusQueryResult>();

            CreateMap<Log, GetFailedLogQueryResult>();
        }
    }
}
