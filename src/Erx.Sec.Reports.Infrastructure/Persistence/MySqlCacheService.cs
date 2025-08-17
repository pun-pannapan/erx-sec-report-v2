using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Domain.Models.MySql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Position = Erx.Sec.Reports.Domain.Models.MySql.Position;

namespace Erx.Sec.Reports.Infrastructure.Persistence
{
    internal class MySqlCacheService : IMySqlRepository
    {
        private readonly IMySqlRepository _repository;
        private readonly ICache _cache;

        public MySqlCacheService(IMySqlRepository repository, ICache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds) =>
            _repository.GetAccountNamesDictionaryAsync(accountIds);

        public async Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync()
        {
            var key = $"{nameof(MySqlCacheService)}.{nameof(GetAccountNamesDictionaryAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<Dictionary<int, string>>(key);
                return cached;
            }

            var value = await _repository.GetAccountNamesDictionaryAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync()
        {
            var key = $"{nameof(MySqlCacheService)}.{nameof(GetAccountIdsDictionaryAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<Dictionary<string, int>>(key);
                return cached;
            }

            var value = await _repository.GetAccountIdsDictionaryAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public Task<List<Position>> GetAccountPositionsAsync() => _repository.GetAccountPositionsAsync();

        public Task<List<Position>> GetAccountPositionsAsync(DateTime utcDateTime) =>
            _repository.GetAccountPositionsAsync(utcDateTime);

        public IAsyncEnumerable<List<AssetManagerAccountState>> GetDepositKeysAsync(int size) =>
            _repository.GetDepositKeysAsync(size);

        public Task<DepositHistory> GetDepositHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params DepositTicketStatus[] statuses) =>
            _repository.GetDepositHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, assetId, statuses);

        public Task<WithdrawHistory> GetWithdrawHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, params WithdrawTicketStatus[] statuses) =>
            _repository.GetWithdrawHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, assetId, statuses);

        public Task<TradeHistory> GetTradeHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size, int? fromRecord, int? instrumentId = default, Side? side = default) =>
            _repository.GetTradeHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, instrumentId, side);

        public Task<TransferHistory> GetTransferHistoryAsync(int accountId, DateTime fromDateTime, DateTime toDateTime, int? size = default, int? fromRecord = default, int? assetId = default, TransferState? state = default, TransferType? type = default) =>
            _repository.GetTransferHistoryAsync(accountId, fromDateTime, toDateTime, size, fromRecord, assetId, state, type);

        public Task<IEnumerable<DailyTradeConfirmation>> GetDailyTradeConfirmationAsync(DateTime fromDateTimeUtc,
            DateTime toDateTimeUtc) => _repository.GetDailyTradeConfirmationAsync(fromDateTimeUtc, toDateTimeUtc);

        public Task<IEnumerable<Order>> GetDailyOrdersAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
            _repository.GetDailyOrdersAsync(fromDateTimeUtc, toDateTimeUtc);

        public Task<IEnumerable<OrderByState>> GetOrderStatesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
            _repository.GetOrderStatesAsync(fromDateTimeUtc, toDateTimeUtc);

        public Task<IEnumerable<Trade>> GetDailyTradesAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc) =>
            _repository.GetDailyTradesAsync(fromDateTimeUtc, toDateTimeUtc);

        public Task<IEnumerable<DailyTradeWithOrder>> GetDailyTradesWithOrderAsync(DateTime utcFromDateTime, DateTime utcToDateTime) =>
            _repository.GetDailyTradesWithOrderAsync(utcFromDateTime, utcToDateTime);

        public Task<IEnumerable<DepositTransaction>> GetDailyDepositTransactionsAsync(DateTime fromDateTimeUtc,
            DateTime toDateTimeUtc) =>
            _repository.GetDailyDepositTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);

        public Task<IEnumerable<TransferTransaction>> GetDailyTransferTransactionsAsync(DateTime fromDateTimeUtc,
            DateTime toDateTimeUtc) =>
            _repository.GetDailyTransferTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);

        public Task<IEnumerable<WithdrawTransaction>> GetDailyWithdrawTransactionsAsync(DateTime fromDateTimeUtc,
            DateTime toDateTimeUtc) =>
            _repository.GetDailyWithdrawTransactionsAsync(fromDateTimeUtc, toDateTimeUtc);

        public async Task<InstrumentFee> GetFeeByInstrumentAsync(int instrumentId, int accountId = 0)
        {
            var key = $"{nameof(MySqlCacheService)}.{nameof(GetFeeByInstrumentAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<InstrumentFee>(key);
                return cached;
            }

            var value = await _repository.GetFeeByInstrumentAsync(instrumentId, accountId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<LoyaltyFeeProduct> GetLoyaltyFeeAsync()
        {
            var key = $"{nameof(MySqlCacheService)}.{nameof(GetLoyaltyFeeAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<LoyaltyFeeProduct>(key);
                return cached;
            }

            var value = await _repository.GetLoyaltyFeeAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public Task<List<DailyReconciliationReport>> GetDailyCashReconciliationReportAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int productId) =>
            _repository.GetDailyCashReconciliationReportAsync(utcFromDateTime, utcToDateTime, productId);

        public Task<List<DailyReconciliationReport>> GetDailyTokenReconciliationReportAsync(DateTime utcFromDateTime,
            DateTime utcToDateTime, int productId) =>
            _repository.GetDailyTokenReconciliationReportAsync(utcFromDateTime, utcToDateTime, productId);

        public async Task<List<Product>> GetProductsAsync()
        {
            var key = $"{nameof(MySqlCacheService)}.{nameof(GetProductsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<Product>>(key);
                return cached;
            }

            var value = await _repository.GetProductsAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public Task<List<TaxInvoice>> GetTradingFeeTaxInvoiceAsync(DateTime utcFromDateTime, DateTime utcToDateTime, int accountId) =>
            _repository.GetTradingFeeTaxInvoiceAsync(utcFromDateTime, utcToDateTime, accountId);

        public Task<LatestTradePrice> GetLatestTradePrice(int instrumentId, DateTime utcDateTime) =>
            _repository.GetLatestTradePrice(instrumentId, utcDateTime);

        public async Task<List<Instrument>> GetInstrumentsAsync()
        {
            var key = $"{nameof(MySqlCacheService)}.{nameof(GetInstrumentsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<Instrument>>(key);
                return cached;
            }

            var value = await _repository.GetInstrumentsAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }
    }
}
