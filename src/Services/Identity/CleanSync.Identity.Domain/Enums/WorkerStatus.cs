/// <summary>
/// Describes the operational state of a cleaning worker,
/// such as Available, OnJob, OnLeave, or Terminated.
/// 
/// Useful for scheduling, workforce management, and availability tracking
/// in the backend or client dashboards.
/// </summary>


namespace CleanSync.Identity.Domain.Enums
{
    public enum WorkerStatus
    {
        Available = 1,
        OnJob = 2,
        OnLeave = 3,
        Suspended = 4,
        Terminated = 5,
        PendingApproval = 6
    }
}
