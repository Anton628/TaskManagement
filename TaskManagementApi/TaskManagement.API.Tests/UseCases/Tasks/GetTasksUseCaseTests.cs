using FluentAssertions;
using Moq;
using TaskManagement.API.UseCases.Tasks.GetTasks;
using TaskManagement.Domain.Base.Ordering;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.Tests.UseCases.Tasks
{
    public class GetTasksUseCaseTests
    {
        private static Ordering<TaskOrdering> Ord(TaskOrdering field, OrderDirection dir)
            => new()
            { 
                Field = field, 
                Direction = dir 
            };

        [Fact]
        public async Task GetTasks_Should_Construct_TaskFilter_And_Return_Result()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new GetTasksUseCase(repo.Object);

            var request = new GetTasksRequest
            {
                Page = 2,
                PageSize = 25,
                SearchTerm = "Alpha beta",
                Statuses = [TaskItemStatus.InProgress, TaskItemStatus.Completed],
                Orderings =
                [
                    Ord(TaskOrdering.Title, OrderDirection.Desc),
                    Ord(TaskOrdering.Created, OrderDirection.Asc),
                ]
            };

            var ct = new CancellationTokenSource().Token;

            var expected = new PaginatedResult<TaskItem>(
                items:
                [
                    new TaskItem("X", "desc", TaskItemStatus.InProgress)
                ],
                totalCount: 123,
                page: request.Page,
                pageSize: request.PageSize
            );

            TaskFilter? capturedFilter = null;

            repo.Setup(r => r.GetFiltered(It.IsAny<TaskFilter>(), ct))
                .Callback<TaskFilter, CancellationToken>((f, _) => capturedFilter = f)
                .ReturnsAsync(expected);

            // Act
            var result = await useCase.GetTasks(request, ct);

            // Assert: returns the same result from repository
            result.Should().BeSameAs(expected);

            // Assert: filter is mapped correctly
            capturedFilter.Should().NotBeNull();
            capturedFilter!.Page.Should().Be(request.Page);
            capturedFilter.PageSize.Should().Be(request.PageSize);
            capturedFilter.SearchTerm.Should().Be("alpha beta");
            capturedFilter.TaskStatuses.Should().BeEquivalentTo(request.Statuses, opts => opts.WithoutStrictOrdering());
            capturedFilter.Orderings.Should().BeEquivalentTo(request.Orderings, opts => opts.WithStrictOrdering());
        }

        [Fact]
        public async Task GetTasks_Should_Handle_Null_Statuses_And_Orderings_As_Empty()
        {
            // Arrange
            var repo = new Mock<ITaskRepository>(MockBehavior.Strict);
            var useCase = new GetTasksUseCase(repo.Object);

            var request = new GetTasksRequest
            {
                Page = 1,
                PageSize = 10,
                SearchTerm = null,
                Statuses = null,
                Orderings = null
            };

            var ct = CancellationToken.None;

            var expected = new PaginatedResult<TaskItem>(
                items: Array.Empty<TaskItem>(),
                totalCount: 0,
                page: 1,
                pageSize: 10
            );

            TaskFilter? capturedFilter = null;

            repo.Setup(r => r.GetFiltered(It.IsAny<TaskFilter>(), ct))
                .Callback<TaskFilter, CancellationToken>((f, _) => capturedFilter = f)
                .ReturnsAsync(expected);

            // Act
            var result = await useCase.GetTasks(request, ct);

            // Assert
            result.Should().BeSameAs(expected);

            capturedFilter.Should().NotBeNull();
            capturedFilter!.Page.Should().Be(1);
            capturedFilter.PageSize.Should().Be(10);
            capturedFilter.SearchTerm.Should().BeNull();
            capturedFilter.TaskStatuses.Should().NotBeNull().And.BeEmpty();
            capturedFilter.Orderings.Should().NotBeNull().And.BeEmpty();
        }
    }
}
