using FluentAssertions;
using Moq;
using TaskManagement.API.UseCases.Tasks.UpdateTask;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.Tests.UseCases.Tasks
{
    public class UpdateTaskUseCaseTests
    {
        private static TaskItem NewTask(string title = "Initial title", string? description = "Initial desc", TaskItemStatus status = TaskItemStatus.NotStarted)
            => new(title, description, status);

        private static UpdateTaskRequest NewRequest(Guid? id = null, string title = "Updated title", string? description = "Updated desc")
            => new()
            {
                Id = id ?? Guid.NewGuid(),
                Title = title,
                Description = description
            };

        [Fact]
        public async Task UpdateTask_Should_Load_Update_And_Persist()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskUseCase(repo.Object);

            var existing = NewTask("Old", "Old desc", TaskItemStatus.InProgress);
            var request = NewRequest(Guid.NewGuid(), "New title", "New desc");
            var ct = new CancellationTokenSource().Token;

            repo.Setup(r => r.GetById(request.Id, ct))
                .ReturnsAsync(existing);

            repo.Setup(r => r.UpdateTask(existing, ct))
                .ReturnsAsync(existing);

            // Act
            var result = await useCase.UpdateTask(request, ct);

            // Assert
            result.Should().BeSameAs(existing);
            result.Title.Should().Be("New title");
            result.Description.Should().Be("New desc");
        }

        [Fact]
        public async Task UpdateTask_Should_Throw_NotFound_When_Entity_Missing()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskUseCase(repo.Object);

            var request = NewRequest();
            var ct = CancellationToken.None;

            repo.Setup(r => r.GetById(request.Id, ct))
                .ReturnsAsync((TaskItem?)null);

            // Act
            Func<Task> act = async () => await useCase.UpdateTask(request, ct);

            // Assert
            var ex = await act.Should().ThrowAsync<NotFoundException>();
            ex.Which.EntityId.Should().Be(request.Id);
            ex.Which.EntityType.Should().Be(typeof(TaskItem));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateTask_Should_Throw_ValidationException_When_Title_Invalid(string? badTitle)
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskUseCase(repo.Object);

            var existing = NewTask("Old", "Old desc");
            var request = NewRequest(Guid.NewGuid(), badTitle!, "desc");
            var ct = CancellationToken.None;

            repo.Setup(r => r.GetById(request.Id, ct))
                .ReturnsAsync(existing);

            // Act
            Func<Task> act = async () => await useCase.UpdateTask(request, ct);

            // Assert
            await act.Should().ThrowAsync<ValidatorException>();
        }

        [Fact]
        public async Task UpdateTask_Should_Throw_ValidationException_When_Title_Too_Long()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskUseCase(repo.Object);

            var existing = NewTask("Old", "Old desc");
            var longTitle = new string('x', 101);
            var request = NewRequest(Guid.NewGuid(), longTitle, "desc");
            var ct = CancellationToken.None;

            repo.Setup(r => r.GetById(request.Id, ct))
                .ReturnsAsync(existing);

            // Act
            Func<Task> act = async () => await useCase.UpdateTask(request, ct);

            // Assert
            await act.Should().ThrowAsync<ValidatorException>()
                     .Where(e => e.Errors.Any(err => err.ErrorMessage == "Title cannot exceed 100 characters."));
        }
    }
}
