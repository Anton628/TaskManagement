using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Models;
using TaskManagement.Domain.Tasks.Services.TaskTransitionRules;

namespace TaskManagement.Domain.Tasks.Services
{
    /// <summary>
    /// Validates task status transitions, ensuring that changes
    /// adhere to the allowed domain-defined workflow rules.
    /// </summary>
    public class TaskTransitionValidator
    {
        private readonly List<TaskStatusTransitionRule> _rules;

        public TaskTransitionValidator()
        {
            _rules =
            [
                new NotStartedTransitionRule(),
                new InProgressTransitionRule()
            ];
        }

        public void ValidateTransition(TaskItemStatus current, TaskItemStatus next)
        {
            if (current == next)
                return;

            var rule = _rules.SingleOrDefault(r => r.From == current);

            if (rule == null || !rule.To.Any(r => r == next))
            {
                throw new DomainException($"Transition from {current} to {next} is not allowed.");
            }
        }
    }
}
