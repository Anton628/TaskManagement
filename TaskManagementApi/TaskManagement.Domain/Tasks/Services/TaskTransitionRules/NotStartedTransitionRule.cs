
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Domain.Tasks.Services.TaskTransitionRules
{   
    /// <summary>
    /// Defines the allowed status transitions for tasks
    /// that are in the NotStarted state.
    /// </summary>
    public class NotStartedTransitionRule : TaskStatusTransitionRule
    {
        public override TaskItemStatus From => TaskItemStatus.NotStarted;

        public override IEnumerable<TaskItemStatus> To => [TaskItemStatus.InProgress, TaskItemStatus.Cancelled];
    }
}
