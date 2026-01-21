using FluentAssertions;
using Moq;
using TaskManagement.API.UseCases.Tasks.CreateTask;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.Tests.UseCases.Tasks
{
    public class CreateTaskUseCaseTests
    {
        private static CreateTaskRequest NewRequest(string title = "Valid title", string? description = "Some description")
            => new()
            {
                Title = title,
                Description = description
            };

        [Fact]
        public async Task CreateTask_Should_Create_TaskItem_And_Persist()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new CreateTaskUseCase(repo.Object);
            var request = NewRequest("Implement ordering", "By Title then Status");
            var ct = new CancellationTokenSource().Token;

            TaskItem? captured = null;

            repo.Setup(r => r.AddTask(It.IsAny<TaskItem>(), ct))
                .Callback<TaskItem, CancellationToken>((t, _) => captured = t)
                .ReturnsAsync((TaskItem t, CancellationToken _) => t);

            // Act
            var result = await useCase.CreateTask(request, ct);

            // Assert
            result.Should().NotBeNull();
            captured.Should().NotBeNull();
            result.Should().BeSameAs(captured);

            result.Title.Should().Be("Implement ordering");
            result.Description.Should().Be("By Title then Status");
            result.Status.Should().Be(TaskItemStatus.NotStarted);
        }

        [Fact]
        public async Task CreateTask_Should_Succeed_When_Description_Is_Null()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new CreateTaskUseCase(repo.Object);
            var request = NewRequest("Title only", null);
            var ct = CancellationToken.None;

            repo.Setup(r => r.AddTask(It.IsAny<TaskItem>(), ct))
                .ReturnsAsync((TaskItem t, CancellationToken _) => t);

            // Act
            var result = await useCase.CreateTask(request, ct);

            // Assert
            result.Title.Should().Be("Title only");
            result.Description.Should().BeNull();
            result.Status.Should().Be(TaskItemStatus.NotStarted);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateTask_Should_Throw_When_Title_Is_Invalid(string? badTitle)
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new CreateTaskUseCase(repo.Object);
            var request = NewRequest(badTitle!, "desc");
            var ct = CancellationToken.None;

            // Act
            Func<Task> act = async () => await useCase.CreateTask(request, ct);

            // Assert
            await act.Should().ThrowAsync<ValidatorException>();
        }
    }
}
