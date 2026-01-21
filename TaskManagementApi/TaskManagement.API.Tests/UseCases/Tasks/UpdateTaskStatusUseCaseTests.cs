using FluentAssertions;
using Moq;
using TaskManagement.API.UseCases.Tasks.UpdateTaskStatus;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.Tests.UseCases.Tasks
{
    public sealed class UpdateTaskStatusUseCaseTests
    {
        private static TaskItem NewTask(string title = "Title", string? desc = "Desc", TaskItemStatus status = TaskItemStatus.NotStarted)
            => new(title, desc, status);

        private static UpdateTaskStatusRequest NewRequest(Guid? id = null, TaskItemStatus status = TaskItemStatus.InProgress)
            => new()
            {
                Id = id ?? Guid.NewGuid(),
                Status = status
            };

        [Fact]
        public async Task UpdateTask_Should_Update_Status_And_Persist()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskStatusUseCase(repo.Object);

            var existing = NewTask("Feature", "desc", TaskItemStatus.NotStarted);
            var request = NewRequest(Guid.NewGuid(), TaskItemStatus.InProgress);
            var ct = new CancellationTokenSource().Token;

            repo.Setup(r => r.GetById(request.Id, ct))
                .ReturnsAsync(existing);

            repo.Setup(r => r.UpdateTask(existing, ct))
                .ReturnsAsync(existing);

            // Act
            await useCase.UpdateTask(request, ct);

            // Assert
            existing.Status.Should().Be(TaskItemStatus.InProgress);
        }

        [Fact]
        public async Task UpdateTask_Should_Throw_NotFound_When_Entity_Missing()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskStatusUseCase(repo.Object);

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

        [Fact]
        public async Task UpdateTask_Should_Propagate_DomainException_For_Invalid_Transition()
        {
            // Arrange
            // Invalid according to your rules: InProgress -> NotStarted (going back is disallowed)
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskStatusUseCase(repo.Object);

            var existing = NewTask("Feature", "desc", TaskItemStatus.InProgress);
            var request = NewRequest(Guid.NewGuid(), TaskItemStatus.NotStarted);
            var ct = CancellationToken.None;

            repo.Setup(r => r.GetById(request.Id, ct)).ReturnsAsync(existing);

            // Act
            Func<Task> act = async () => await useCase.UpdateTask(request, ct);

            // Assert
            await act.Should().ThrowAsync<DomainException>()
                .WithMessage("Transition from InProgress to NotStarted is not allowed.");
        }

        [Fact]
        public async Task UpdateTask_Should_Allow_NoOp_Transition_And_Persist()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new UpdateTaskStatusUseCase(repo.Object);

            var existing = NewTask("Feature", "desc", TaskItemStatus.NotStarted);
            var request = NewRequest(Guid.NewGuid(), TaskItemStatus.NotStarted);
            var ct = CancellationToken.None;

            repo.Setup(r => r.GetById(request.Id, ct)).ReturnsAsync(existing);
            repo.Setup(r => r.UpdateTask(existing, ct)).ReturnsAsync(existing);

            // Act
            await useCase.UpdateTask(request, ct);

            // Assert
            existing.Status.Should().Be(TaskItemStatus.NotStarted);
        }
    }
}
