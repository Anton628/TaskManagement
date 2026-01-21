using FluentAssertions;
using Moq;
using TaskManagement.API.UseCases.Tasks.DeleteTask;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.Tests.UseCases.Tasks
{
    public class DeleteTaskUseCaseTests
    {
        private static TaskItem NewTask(string title = "t", string? description = "d", TaskItemStatus status = TaskItemStatus.NotStarted)
            => new(title, description, status);

        [Fact]
        public async Task DeleteTask_Should_Delete_When_Task_Exists()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new DeleteTaskUseCase(repo.Object);
            var id = Guid.NewGuid();
            var ct = new CancellationTokenSource().Token;
            var existing = NewTask("ToDelete", "Desc", TaskItemStatus.NotStarted);

            repo.Setup(r => r.GetById(id, ct)).ReturnsAsync(existing);
            repo.Setup(r => r.DeleteTask(existing, ct)).Returns(Task.CompletedTask);

            // Act
            await useCase.DeleteTask(id, ct);

            // Assert
            repo.Verify(r => r.GetById(id, ct), Times.Once);
            repo.Verify(r => r.DeleteTask(existing, ct), Times.Once);
            repo.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task DeleteTask_Should_Throw_NotFound_When_Task_Does_Not_Exist()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new DeleteTaskUseCase(repo.Object);
            var id = Guid.NewGuid();
            var ct = CancellationToken.None;

            repo.Setup(r => r.GetById(id, ct)).ReturnsAsync((TaskItem?)null);

            // Act
            Func<Task> act = async () => await useCase.DeleteTask(id, ct);

            // Assert
            var ex = await act.Should().ThrowAsync<NotFoundException>();
            ex.Which.EntityId.Should().Be(id);
            ex.Which.EntityType.Should().Be(typeof(TaskItem));
        }
    }
}
