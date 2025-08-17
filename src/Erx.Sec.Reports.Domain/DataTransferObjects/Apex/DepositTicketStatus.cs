namespace Erx.Sec.Reports.Domain.DataTransferObjects.Apex
{
    public enum DepositTicketStatus
    {
        New,
        AdminProcessing,
        Accepted,
        Rejected,
        SystemProcessing,
        FullyProcessed,
        Failed,
        Pending,
        Confirmed,
        AmlProcessing,
        AmlAccepted,
        AmlRejected,
        AmlFailed,
        LimitsAccepted,
        LimitsRejected
    }
}
