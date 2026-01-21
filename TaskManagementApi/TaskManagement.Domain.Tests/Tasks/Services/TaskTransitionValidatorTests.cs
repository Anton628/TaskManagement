using FluentAssertions;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Models;
using TaskManagement.Domain.Tasks.Services;

namespace TaskManagement.Domain.Tests.Tasks.Services
{
    public class TaskTransitionValidatorTests
    {
        private readonly TaskTransitionValidator _validator = new TaskTransitionValidator();

        [Theory]
        [InlineData(TaskItemStatus.NotStarted)]
        [InlineData(TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.Completed)]
        [InlineData(TaskItemStatus.Cancelled)]
        public void ValidateTransition_Should_NotThrow_When_Transition_To_Same_Status(TaskItemStatus status)
        {
            // Act
            Action act = () => _validator.ValidateTransition(status, status);

            // Assert
            act.Should().NotThrow();
        }

        [Theory]
        // From NotStarted
        [InlineData(TaskItemStatus.NotStarted, TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.NotStarted, TaskItemStatus.Cancelled)]
        // From InProgress
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.Completed)]
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.Cancelled)]
        public void ValidateTransition_Should_Allow_Configured_Transitions(TaskItemStatus from, TaskItemStatus to)
        {
            // Act
            Action act = () => _validator.ValidateTransition(from, to);

            // Assert
            act.Should().NotThrow();
        }

        [Theory]
        // From NotStarted — disallow Completed directly
        [InlineData(TaskItemStatus.NotStarted, TaskItemStatus.Completed)]
        // From InProgress — disallow going back to NotStarted
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.NotStarted)]
        // From Completed — no outgoing transitions configured
        [InlineData(TaskItemStatus.Completed, TaskItemStatus.NotStarted)]
        [InlineData(TaskItemStatus.Completed, TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.Completed, TaskItemStatus.Cancelled)]
        // From Cancelled — no outgoing transitions configured
        [InlineData(TaskItemStatus.Cancelled, TaskItemStatus.NotStarted)]
        [InlineData(TaskItemStatus.Cancelled, TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.Cancelled, TaskItemStatus.Completed)]
        public void ValidateTransition_Should_Throw_For_Disallowed_Transitions(TaskItemStatus from, TaskItemStatus to)
        {
            // Act
            Action act = () => _validator.ValidateTransition(from, to);

            // Assert
            act.Should()
               .Throw<DomainException>()
               .WithMessage($"Transition from {from} to {to} is not allowed.");
        }
    }
}
