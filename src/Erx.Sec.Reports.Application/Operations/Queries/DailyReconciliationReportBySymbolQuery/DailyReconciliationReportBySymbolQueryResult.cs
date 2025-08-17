using CsvHelper.Configuration.Attributes;

namespace Erx.Sec.Reports.Application.Operations.Queries.DailyReconciliationReportBySymbolQuery
{
    public class DailyReconciliationReportBySymbolQueryResult
    {
        [Name("investor_id")]
        public string InvestorId { get; set; }
        [Name("customer_name")]
        public string CustomerName { get; set; }
        [Name("email_address")]
        public string EmailAddress { get; set; }
        [Name("account_id")]
        public string AccountId { get; set; }
        [Name("previous_asset_balance")]
        public decimal PreviousBalance { get; set; }
        [Name("deposit")]
        public decimal Deposit { get; set; }
        [Name("withdraw")]
        public decimal Withdraw { get; set; }
        [Name("transfer_in")]
        public decimal TransferIn { get; set; }
        [Name("transfer_out")]
        public decimal TransferOut { get; set; }
        [Name("buy")]
        public decimal Buy { get; set; }
        [Name("sell")]
        public decimal Sell { get; set; }
        [Name("commission")]
        public decimal FeeExcludeVat { get; set; }
        [Name("withdrawal_fee")]
        public decimal WithdrawalFeeExcludeVat { get; set; }
        [Name("vat")]
        public decimal Vat { get; set; }
        [Name("current_balance")]
        public decimal CurrentBalance { get; set; }

        [Ignore]
        public decimal Fee { get; set; }
        [Ignore]
        public decimal WithdrawalFee { get; set; }
        [Ignore]
        public string OktaId { get; set; }
    }
}
