namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class Position
    {
        public string InvestorId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public int OMSId { get; set; }
        public int AccountId { get; set; }
        public string ProductSymbol { get; set; }
        public int ProductId { get; set; }
        public decimal Amount { get; set; }
        public decimal Hold { get; set; }
        public decimal PendingDeposits { get; set; }
        public decimal PendingWithdraws { get; set; }
        public decimal TotalDayDeposits { get; set; }
        public decimal TotalMonthDeposits { get; set; }
        public decimal TotalYearDeposits { get; set; }
        public decimal TotalDayDepositNotional { get; set; }
        public decimal TotalMonthDepositNotional { get; set; }
        public decimal TotalYearDepositNotional { get; set; }
        public decimal TotalDayWithdraws { get; set; }
        public decimal TotalMonthWithdraws { get; set; }
        public decimal TotalYearWithdraws { get; set; }
        public decimal TotalDayWithdrawNotional { get; set; }
        public decimal TotalMonthWithdrawNotional { get; set; }
        public decimal TotalYearWithdrawNotional { get; set; }
        public decimal NotionalProductId { get; set; }
        public string NotionalProductSymbol { get; set; }
        public decimal NotionalValue { get; set; }
        public decimal NotionalHoldAmount { get; set; }
        public decimal NotionalRate { get; set; }
    }
}
