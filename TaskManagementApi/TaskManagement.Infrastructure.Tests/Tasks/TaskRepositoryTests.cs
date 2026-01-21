using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Base.Ordering;
using TaskManagement.Domain.Tasks.Models;
using TaskManagement.Infrastructure.Database;
using TaskManagement.Infrastructure.Tasks.Repositories;

namespace TaskManagement.Infrastructure.Tests.Tasks
{
    public class TaskRepositoryTests : IAsyncLifetime
    {
        private SqliteConnection _connection = default!;

        public async Task InitializeAsync()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            await _connection.OpenAsync();
        }

        public async Task DisposeAsync()
        {
            await _connection.DisposeAsync();
        }

        private TaskManagementContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<TaskManagementContext>()
                .UseSqlite(_connection)
                .EnableSensitiveDataLogging()
                .Options;

            var ctx = new TaskManagementContext(options);
            ctx.Database.EnsureCreated();

            return ctx;
        }

        private static List<TaskItem> SeedTasks(TaskManagementContext ctx)
        {
            var tasks = new List<TaskItem>
            {
                new("alpha",  "first task",  TaskItemStatus.NotStarted),
                new("beta",   "second task", TaskItemStatus.InProgress),
                new("apple",  "fruit task",  TaskItemStatus.Completed),
                new("bravo",  "third task contains al",  TaskItemStatus.NotStarted),
                new("zeta",   "last task",   TaskItemStatus.InProgress),
                new("Alpine", "mountain",    TaskItemStatus.NotStarted),
                new("alpha",  "duplicate",   TaskItemStatus.Cancelled),
            };

            ctx.Tasks.AddRange(tasks);
            ctx.SaveChanges();
            return tasks;
        }


        private static List<TaskItem> SeedTasksWithNullDescription(TaskManagementContext ctx)
        {
            var tasks = SeedTasks(ctx);

            var extra = new TaskItem("null-desc", null, TaskItemStatus.NotStarted);
            ctx.Tasks.Add(extra);
            ctx.SaveChanges();

            return ctx.Tasks.AsNoTracking().ToList();
        }


        private static List<TaskItem> SeedTasksWithCreated(TaskManagementContext ctx)
        {
            var tasks = SeedTasks(ctx);

            var baseTime = new DateTime(2023, 01, 01, 0, 0, 0, DateTimeKind.Utc);
            for (int i = 0; i < tasks.Count; i++)
            {
                ctx.Entry(tasks[i]).Property(t => t.Created).CurrentValue = baseTime.AddMinutes(i);
            }

            ctx.SaveChanges();
            return tasks;
        }


        private static TaskFilter BuildFilter(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            IEnumerable<TaskItemStatus>? statuses = null,
            IReadOnlyList<Ordering<TaskOrdering>>? orderings = null)
        {
            return new TaskFilter(
                page,
                pageSize,
                search,                            
                statuses ?? Array.Empty<TaskItemStatus>(),
                orderings ?? Array.Empty<Ordering<TaskOrdering>>());
        }

        private static Ordering<TaskOrdering> Ord(TaskOrdering field, OrderDirection dir)
            => new()
            { 
                Field = field, 
                Direction = dir 
            };

        [Fact]
        public async Task AddTask_ShouldPersist()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);

            var task = new TaskItem("new task", "desc", TaskItemStatus.NotStarted);

            var saved = await repo.AddTask(task, CancellationToken.None);

            saved.Id.Should().NotBeEmpty();
            (await ctx.Tasks.CountAsync()).Should().Be(1);
        }

        [Fact]
        public async Task GetById_ShouldReturn_Task()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            var seeded = SeedTasks(ctx);

            var any = seeded.First();

            var found = await repo.GetById(any.Id, CancellationToken.None);

            found.Should().NotBeNull();
            found!.Id.Should().Be(any.Id);
            found.Title.Should().Be(any.Title);
        }

        [Fact]
        public async Task UpdateTask_ShouldPersist_Changes()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            var seeded = SeedTasks(ctx);

            var entity = seeded.First();
            entity.UpdateDetails("renamed", "updated desc");

            var updated = await repo.UpdateTask(entity, CancellationToken.None);

            updated.Title.Should().Be("renamed");
            updated.Description.Should().Be("updated desc");

            var reloaded = await ctx.Tasks.SingleAsync(t => t.Id == entity.Id);
            reloaded.Title.Should().Be("renamed");
        }

        [Fact]
        public async Task DeleteTask_ShouldRemove_Entity()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            var seeded = SeedTasks(ctx);

            var entity = seeded.Last();

            await repo.DeleteTask(entity, CancellationToken.None);

            (await ctx.Tasks.AnyAsync(t => t.Id == entity.Id)).Should().BeFalse();
        }

        [Fact]
        public async Task GetFiltered_ShouldFilter_By_SearchTerm_In_Title_And_Description()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                search: "al");

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.TotalCount.Should().Be(4);
            result.Items.Should().Contain(i => i.Title.Equals("alpha", StringComparison.OrdinalIgnoreCase));
            result.Items.Should().Contain(i => i.Title.Equals("Alpine", StringComparison.OrdinalIgnoreCase));
            result.Items.Should().Contain(i => i.Title.Equals("bravo", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task GetFiltered_ShouldFilter_By_Statuses()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                statuses: [TaskItemStatus.NotStarted]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Should().OnlyContain(t => t.Status == TaskItemStatus.NotStarted);
            result.TotalCount.Should().Be(3);
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Title_Asc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Title, OrderDirection.Asc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Select(i => i.Title).Should().BeInAscendingOrder(StringComparer.Ordinal);
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Title_Asc_Then_Status_Desc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings:
                [
                    Ord(TaskOrdering.Title, OrderDirection.Asc),
                    Ord(TaskOrdering.Status, OrderDirection.Desc),
                ]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            var titles = result.Items.Select(i => i.Title).ToList();
            titles.Should().BeInAscendingOrder(StringComparer.Ordinal);

            var alphaGroup = result.Items.Where(i => i.Title.Equals("alpha", StringComparison.OrdinalIgnoreCase)).ToList();
            alphaGroup.Select(i => i.Status).Should().BeInDescendingOrder();
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Description_Asc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Description, OrderDirection.Asc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items
                .Select(i => i.Description ?? string.Empty)
                .Should().BeInAscendingOrder(StringComparer.Ordinal);
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Description_Desc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Description, OrderDirection.Desc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items
                .Select(i => i.Description ?? string.Empty)
                .Should().BeInDescendingOrder(StringComparer.Ordinal);
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Title_Asc_Then_Description_Asc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings:
                [
                    Ord(TaskOrdering.Title,       OrderDirection.Asc),
                    Ord(TaskOrdering.Description, OrderDirection.Asc)
                ]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            var titles = result.Items.Select(i => i.Title).ToList();
            titles.Should().BeInAscendingOrder(StringComparer.Ordinal);

            foreach (var grp in result.Items.GroupBy(i => i.Title))
            {
                grp.Select(i => i.Description ?? string.Empty)
                   .Should().BeInAscendingOrder(StringComparer.Ordinal);
            }
        }


        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Description_Asc_With_Nulls_First()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasksWithNullDescription(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Description, OrderDirection.Asc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Should().NotBeEmpty();

            result.Items.First().Description.Should().BeNull();

            result.Items.Skip(1)
                .Select(i => i.Description ?? string.Empty)
                .Should().BeInAscendingOrder(StringComparer.Ordinal);
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Description_Desc_With_Nulls_Last()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasksWithNullDescription(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Description, OrderDirection.Desc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Should().NotBeEmpty();

            result.Items.Last().Description.Should().BeNull();

            result.Items.Take(result.Items.Count - 1)
                .Select(i => i.Description ?? string.Empty)
                .Should().BeInDescendingOrder(StringComparer.Ordinal);
        }


        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Title_Desc_Then_Description_Asc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings:
                [
                    Ord(TaskOrdering.Title,       OrderDirection.Desc),
                    Ord(TaskOrdering.Description, OrderDirection.Asc)
                ]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            var titles = result.Items.Select(i => i.Title).ToList();
            titles.Should().BeInDescendingOrder(StringComparer.Ordinal);

            foreach (var grp in result.Items.GroupBy(i => i.Title))
            {
                grp.Select(i => i.Description ?? string.Empty)
                   .Should().BeInAscendingOrder(StringComparer.Ordinal);
            }
        }


        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Status_Asc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Status, OrderDirection.Asc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Select(i => i.Status).Should().BeInAscendingOrder();
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Status_Desc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Status, OrderDirection.Desc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Select(i => i.Status).Should().BeInDescendingOrder();
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Created_Asc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasksWithCreated(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Created, OrderDirection.Asc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Select(i => i.Created).Should().BeInAscendingOrder();
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Created_Desc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasksWithCreated(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings: [Ord(TaskOrdering.Created, OrderDirection.Desc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Items.Select(i => i.Created).Should().BeInDescendingOrder();
        }

        [Fact]
        public async Task GetFiltered_ShouldOrder_By_Status_Asc_Then_Created_Desc()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasksWithCreated(ctx);

            var filter = BuildFilter(
                page: 1, pageSize: 50,
                orderings:
                [
                    Ord(TaskOrdering.Status,  OrderDirection.Asc),
            Ord(TaskOrdering.Created, OrderDirection.Desc)
                ]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            var statuses = result.Items.Select(i => i.Status).ToList();
            statuses.Should().BeInAscendingOrder();

            foreach (var group in result.Items.GroupBy(i => i.Status))
            {
                group.Select(i => i.Created).Should().BeInDescendingOrder();
            }
        }


        [Fact]
        public async Task GetFiltered_ShouldPaginate_Correctly()
        {
            using var ctx = CreateContext();
            var repo = new TaskRepository(ctx);
            SeedTasks(ctx);

            var filter = BuildFilter(
                page: 2,
                pageSize: 2,
                orderings: [Ord(TaskOrdering.Title, OrderDirection.Asc)]);

            var result = await repo.GetFiltered(filter, CancellationToken.None);

            result.Page.Should().Be(2);
            result.PageSize.Should().Be(2);

            result.TotalCount.Should().Be(await ctx.Tasks.CountAsync());
        }
    }
}
