using Erx.Sec.Reports.Domain.Enums;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission
{
    public class CreateWalletRequest
    {
        public int? AccountId { get; set; }
        public int ProductId { get; set; }
        public string WalletAddress { get; set; }
        public string TokenType { get; set; }
        public string Username { get; set; }
        public WalletType WalletType { get; set; }
        public bool IsExternalWallet { get; set; }
    }
}
