using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Domain.Tasks.Services.TaskTransitionRules
{
    /// <summary>
    /// Defines the allowed status transitions for tasks
    /// that are in the InProgress state.
    /// </summary>
    public class InProgressTransitionRule : TaskStatusTransitionRule
    {
        public override TaskItemStatus From => TaskItemStatus.InProgress;

        public override IEnumerable<TaskItemStatus> To => [TaskItemStatus.Completed, TaskItemStatus.Cancelled];
    }
}
