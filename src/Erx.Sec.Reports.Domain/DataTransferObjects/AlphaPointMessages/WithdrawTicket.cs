using System;

namespace Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages
{
    public class WithdrawTicket
    {
        public int AssetManagerId { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public int AssetId { get; set; }
        public string AssetName { get; set; }
        public decimal Amount { get; set; }
        public decimal NotionalValue { get; set; }
        public int NotionalProductId { get; set; }
        public string TemplateForm { get; set; }
        public string TemplateFormType { get; set; }
        public int OMSId { get; set; }
        public string RequestCode { get; set; }
        public string RequestIP { get; set; }
        public int RequestUserId { get; set; }
        public string RequestUserName { get; set; }
        public int OperatorId { get; set; }
        public string Status { get; set; }
        public decimal FeeAmt { get; set; }
        public int UpdatedByUser { get; set; }
        public string UpdatedByUserName { get; set; }
        public int TicketNumber { get; set; }
        public string WithdrawTransactionDetails { get; set; }
        public object RejectReason { get; set; }
        public DateTime CreatedTimestamp { get; set; }
        public DateTime LastUpdateTimestamp { get; set; }
        public long CreatedTimestampTick { get; set; }
        public long LastUpdateTimestampTick { get; set; }
        public CommentObject[] Comments { get; set; }
        public object[] Attachments { get; set; }
        public object[] AuditLog { get; set; }
        public WithdrawTransactionDetailsObject WithdrawTransactionDetailsObject { get; set; }
        public TemplateFormObject TemplateFormObject { get; set; }
    }

    public class WithdrawTransactionDetailsObject
    {
        public string TxId { get; set; }
        public string ExternalAddress { get; set; }
        public decimal Amount { get; set; }
        public bool Confirmed { get; set; }
        public DateTime LastUpdated { get; set; }
        public DateTime TimeSubmitted { get; set; }
        public object AccountProviderName { get; set; }
        public int AccountProviderId { get; set; }
    }

    public class CommentObject
    {
        public int CommentId { get; set; }
        public int EnteredBy { get; set; }
        public DateTime EnteredDateTime { get; set; }
        public long EnteredDateTimeTick { get; set; }
        public string Comment { get; set; }
        public int OperatorId { get; set; }
        public int OMSId { get; set; }
        public string TicketCode { get; set; }
        public int TicketId { get; set; }
    }

    public class TemplateFormObject
    {
        public string TemplateType { get; set; }
        public string Comment { get; set; }
        public string ExternalAddress { get; set; }
        public decimal Amount { get; set; }
    }
}
