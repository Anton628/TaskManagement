namespace TaskManagement.Domain.Tasks.Models
{
    /// <summary>
    /// Represents the possible lifecycle states of a task,
    /// indicating its current progress and completion status.
    /// </summary>
    public enum TaskItemStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Cancelled
    }
}
