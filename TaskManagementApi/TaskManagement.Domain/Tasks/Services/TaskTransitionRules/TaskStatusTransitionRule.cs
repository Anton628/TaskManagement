using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Domain.Tasks.Services.TaskTransitionRules
{
    /// <summary>
    /// Defines a rule base that specifies which task status transitions
    /// are allowed from a given source status.
    /// </summary>
    public abstract class TaskStatusTransitionRule
    {
        public abstract TaskItemStatus From { get; }
        public abstract IEnumerable<TaskItemStatus> To { get; }
    }
}
