using FluentAssertions;
using Moq;
using TaskManagement.API.UseCases.Tasks.GetSingleTask;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.Tests.UseCases.Tasks
{
    public class GetSingleTaskUseCaseTests
    {
        private static TaskItem NewTask(string title = "Title", string? description = "Desc", TaskItemStatus status = TaskItemStatus.NotStarted)
            => new(title, description, status);

        [Fact]
        public async Task GetTask_Should_Return_Task_When_Found()
        {
            // Arrange
            var id = Guid.NewGuid();
            var ct = new CancellationTokenSource().Token;
            var expected = NewTask("Implement feature", "Some description", TaskItemStatus.InProgress);

            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            repo.Setup(r => r.GetById(id, ct)).ReturnsAsync(expected);

            var useCase = new GetSingleTaskUseCase(repo.Object);

            // Act
            var result = await useCase.GetTask(id, ct);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeSameAs(expected);
        }

        [Fact]
        public async Task GetTask_Should_Throw_NotFound_When_Not_Found()
        {
            // Arrange
            var id = Guid.NewGuid();
            var ct = CancellationToken.None;

            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            repo.Setup(r => r.GetById(id, ct)).ReturnsAsync((TaskItem?)null);

            var useCase = new GetSingleTaskUseCase(repo.Object);

            // Act
            Func<Task> act = async () => await useCase.GetTask(id, ct);

            // Assert
            var ex = await act.Should().ThrowAsync<NotFoundException>();
            ex.Which.EntityId.Should().Be(id);
            ex.Which.EntityType.Should().Be(typeof(TaskItem));
        }
    }
}
