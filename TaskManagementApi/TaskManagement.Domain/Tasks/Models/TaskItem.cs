using TaskManagement.Domain.Base;
using TaskManagement.Domain.Tasks.Services;

namespace TaskManagement.Domain.Tasks.Models
{
    /// <summary>
    /// Represents a task domain entity that encapsulates task details,
    /// current status, and domain rules for updating details and
    /// enforcing valid status transitions.
    /// </summary>
    public class TaskItem : Entity
    {
        public string Title { get; private set; } = null!;
        public string? Description { get; private set; }
        public TaskItemStatus Status { get; private set; }

        public TaskItem(string title, string? description, TaskItemStatus status)
        {
            UpdateDetails(title, description);
            Status = status;
        }

        public void UpdateDetails(string title, string? description)
        {
            Title = title;
            Description = description;

            new TaskValidator().ValidateAndThrow(this);
        }

        public void UpdateStatus(TaskItemStatus status)
        {
            new TaskTransitionValidator().ValidateTransition(Status, status);
            Status = status;
        }
    }
}
