using FluentValidation;
using TaskManagement.Domain.Base;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Domain.Tasks.Services
{
    /// <summary>
    /// Validates TaskItem domain rules, ensuring task details
    /// comply with required constraints.
    /// </summary>
    public class TaskValidator : BaseValidator<TaskItem>
    {
        public TaskValidator()
        {
            RuleFor(t => t.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(100)
                .WithMessage("Title cannot exceed 100 characters.");

            RuleFor(t => t.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}