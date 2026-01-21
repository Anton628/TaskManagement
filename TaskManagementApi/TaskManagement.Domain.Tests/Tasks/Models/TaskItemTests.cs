using FluentAssertions;
using FluentValidation;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Domain.Tests.Tasks.Models
{
    public class TaskItemTests
    {
        private static TaskItem NewTask(string title = "Valid title", string? desc = "Valid description", TaskItemStatus status = TaskItemStatus.NotStarted)
            => new(title, desc, status);

        [Fact]
        public void Ctor_Should_Set_Properties_And_Validate()
        {
            // Act
            var task = NewTask("Implement feature X", "Details here", TaskItemStatus.InProgress);

            // Assert
            task.Title.Should().Be("Implement feature X");
            task.Description.Should().Be("Details here");
            task.Status.Should().Be(TaskItemStatus.InProgress);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("     ")]
        public void Ctor_Should_Throw_When_Title_Invalid(string? badTitle)
        {
            // Act
            Action act = () => NewTask(badTitle!, "desc", TaskItemStatus.NotStarted);

            // Assert
            act.Should().Throw<ValidatorException>()
               .Where(ex => ex.Errors.Any(e => e.ErrorMessage == "Title is required."));
        }

        [Fact]
        public void Ctor_Should_Throw_When_Title_Too_Long()
        {
            var longTitle = new string('a', 101);

            Action act = () => NewTask(longTitle, "desc", TaskItemStatus.NotStarted);

            act.Should().Throw<ValidatorException>()
               .Where(ex => ex.Errors.Any(e => e.ErrorMessage == "Title cannot exceed 100 characters."));
        }

        [Fact]
        public void Ctor_Should_Throw_When_Description_Too_Long()
        {
            var longDesc = new string('d', 1001);

            Action act = () => NewTask("Valid", longDesc, TaskItemStatus.NotStarted);

            act.Should().Throw<ValidatorException>()
               .Where(ex => ex.Errors.Any(e => e.ErrorMessage == "Description cannot exceed 1000 characters."));
        }

        [Fact]
        public void UpdateDetails_Should_Update_When_Valid()
        {
            var task = NewTask();

            task.UpdateDetails("Renamed", "Updated description");

            task.Title.Should().Be("Renamed");
            task.Description.Should().Be("Updated description");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void UpdateDetails_Should_Throw_When_Title_Invalid(string? badTitle)
        {
            var task = NewTask();

            Action act = () => task.UpdateDetails(badTitle!, "desc");

            act.Should().Throw<ValidatorException>()
               .Where(ex => ex.Errors.Any(e => e.ErrorMessage == "Title is required."));
        }

        [Fact]
        public void UpdateDetails_Should_Throw_When_Title_Too_Long()
        {
            var task = NewTask();
            var longTitle = new string('a', 101);

            Action act = () => task.UpdateDetails(longTitle, "desc");

            act.Should().Throw<ValidatorException>()
               .Where(ex => ex.Errors.Any(e => e.ErrorMessage == "Title cannot exceed 100 characters."));
        }

        [Fact]
        public void UpdateDetails_Should_Throw_When_Description_Too_Long()
        {
            var task = NewTask();
            var longDesc = new string('d', 1001);

            Action act = () => task.UpdateDetails("Valid", longDesc);

            act.Should().Throw<ValidatorException>()
               .Where(ex => ex.Errors.Any(e => e.ErrorMessage == "Description cannot exceed 1000 characters."));
        }

        [Fact]
        public void UpdateDetails_Should_Allow_Null_Or_Empty_Description()
        {
            var task = NewTask();

            task.UpdateDetails("Valid", null);
            task.Description.Should().BeNull();

            task.UpdateDetails("Valid", "");
            task.Description.Should().BeEmpty();
        }

        [Theory]
        [InlineData(TaskItemStatus.NotStarted, TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.NotStarted, TaskItemStatus.Cancelled)]
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.Completed)]
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.Cancelled)]
        public void UpdateStatus_Should_Allow_Configured_Transitions(TaskItemStatus from, TaskItemStatus to)
        {
            // Arrange
            var task = NewTask(status: from);

            // Act
            Action act = () => task.UpdateStatus(to);

            // Assert
            act.Should().NotThrow();
            task.Status.Should().Be(to);
        }

        [Theory]
        // NotStarted cannot go to Completed directly
        [InlineData(TaskItemStatus.NotStarted, TaskItemStatus.Completed)]
        // InProgress cannot go back to NotStarted
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.NotStarted)]
        // Completed: no outgoing transitions (other than same-state which is allowed and tested below)
        [InlineData(TaskItemStatus.Completed, TaskItemStatus.NotStarted)]
        [InlineData(TaskItemStatus.Completed, TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.Completed, TaskItemStatus.Cancelled)]
        // Cancelled: no outgoing transitions
        [InlineData(TaskItemStatus.Cancelled, TaskItemStatus.NotStarted)]
        [InlineData(TaskItemStatus.Cancelled, TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.Cancelled, TaskItemStatus.Completed)]
        public void UpdateStatus_Should_Throw_For_Disallowed_Transitions(TaskItemStatus from, TaskItemStatus to)
        {
            var task = NewTask(status: from);

            Action act = () => task.UpdateStatus(to);

            act.Should().Throw<DomainException>()
               .WithMessage($"Transition from {from} to {to} is not allowed.");
            task.Status.Should().Be(from);
        }

        [Theory]
        [InlineData(TaskItemStatus.NotStarted)]
        [InlineData(TaskItemStatus.InProgress)]
        [InlineData(TaskItemStatus.Completed)]
        [InlineData(TaskItemStatus.Cancelled)]
        public void UpdateStatus_Should_Allow_NoOp_Transition_To_Same_Status(TaskItemStatus status)
        {
            var task = NewTask(status: status);

            Action act = () => task.UpdateStatus(status);

            act.Should().NotThrow();
            task.Status.Should().Be(status);
        }
    }
}
