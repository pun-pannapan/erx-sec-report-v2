using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models.MySql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Position = Erx.Sec.Reports.Domain.Models.MySql.Position;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IMySqlRepository
    {
        Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds);
        Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync();
        Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync();
        Task<List<Position>> GetAccountPositionsAsync();
        Task<List<Position>> GetAccountPositionsAsync(DateTime utcDateTime);
        IAsyncEnumerable<List<AssetManagerAccountState>> GetDepositKeysAsync(int size);
        Task<DepositHistory> GetDepositHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params DepositTicketStatus[] statuses);
        Task<WithdrawHistory> GetWithdrawHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params WithdrawTicketStatus[] statuses);
        Task<TradeHistory> GetTradeHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? instrumentId = default, Side? side = default);
        Task<TransferHistory> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, TransferState? state = default, TransferType? type = default);

        Task<IEnumerable<DailyTradeConfirmation>> GetDailyTradeConfirmationAsync(DateTime fromDateTimeUtc,
            DateTime toDateTimeUtc);

        Task<IEnumerable<Order>> GetDailyOrdersAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
        Task<IEnumerable<OrderByState>> GetOrderStatesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
        Task<IEnumerable<Trade>> GetDailyTradesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);

        Task<IEnumerable<DailyTradeWithOrder>> GetDailyTradesWithOrderAsync(DateTime utcFromDateTime, DateTime utcToDateTime);

        Task<IEnumerable<DepositTransaction>> GetDailyDepositTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
        Task<IEnumerable<TransferTransaction>> GetDailyTransferTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
        Task<IEnumerable<WithdrawTransaction>> GetDailyWithdrawTransactionsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
        Task<InstrumentFee> GetFeeByInstrumentAsync(int instrumentId, int accountId = 0);
        Task<LoyaltyFeeProduct> GetLoyaltyFeeAsync();
        Task<List<DailyReconciliationReport>> GetDailyCashReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId);
        Task<List<DailyReconciliationReport>> GetDailyTokenReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId);
        Task<List<Product>> GetProductsAsync();
        Task<List<TaxInvoice>> GetTradingFeeTaxInvoiceAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int accountId);
        Task<LatestTradePrice> GetLatestTradePrice(int instrumentId, DateTime utcDateTime);
        Task<List<Instrument>> GetInstrumentsAsync();
    }
}
