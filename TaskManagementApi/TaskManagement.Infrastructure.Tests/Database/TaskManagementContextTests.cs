using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Tasks.Models;
using TaskManagement.Infrastructure.Database;

namespace TaskManagement.Infrastructure.Tests.Database
{
    public sealed class TaskManagementContext_SetCreatedDates_Tests : IAsyncLifetime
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

        [Fact]
        public void SaveChanges_Should_SetCreated_For_Added_Entity()
        {
            using var ctx = CreateContext();

            var before = DateTime.UtcNow;
            var item = new TaskItem("title A", "desc A", TaskItemStatus.NotStarted);

            ctx.Tasks.Add(item);

            ctx.SaveChanges();

            var after = DateTime.UtcNow;

            item.Created.Should().NotBe(default);
            item.Created.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        }

        [Fact]
        public async Task SaveChangesAsync_Should_SetCreated_For_Added_Entity()
        {
            await using var ctx = CreateContext();

            var before = DateTime.UtcNow;
            var item = new TaskItem("title B", "desc B", TaskItemStatus.InProgress);

            ctx.Tasks.Add(item);

            await ctx.SaveChangesAsync();

            var after = DateTime.UtcNow;

            item.Created.Should().NotBe(default);
            item.Created.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        }

        [Fact]
        public void SaveChanges_Should_Not_Change_Created_For_Modified_Entity()
        {
            using var ctx = CreateContext();

            var item = new TaskItem("title C", "desc C", TaskItemStatus.NotStarted);
            ctx.Tasks.Add(item);
            ctx.SaveChanges();

            var createdOriginal = item.Created;

            item.UpdateDetails("title C updated", "desc C updated");
            ctx.Tasks.Update(item);
            ctx.SaveChanges();

            item.Created.Should().Be(createdOriginal);
        }

        [Fact]
        public async Task SaveChangesAsync_Should_Not_Change_Created_For_Modified_Entity()
        {
            await using var ctx = CreateContext();

            var item = new TaskItem("title D", "desc D", TaskItemStatus.NotStarted);
            ctx.Tasks.Add(item);
            await ctx.SaveChangesAsync();

            var createdOriginal = item.Created;

            item.UpdateDetails("title D updated", "desc D updated");
            ctx.Tasks.Update(item);
            await ctx.SaveChangesAsync();

            item.Created.Should().Be(createdOriginal);
        }

        [Fact]
        public void SaveChanges_Should_SetCreated_For_All_Added_Entities_In_Batch()
        {
            using var ctx = CreateContext();

            var a = new TaskItem("title E1", "desc E1", TaskItemStatus.NotStarted);
            var b = new TaskItem("title E2", "desc E2", TaskItemStatus.InProgress);
            var c = new TaskItem("title E3", "desc E3", TaskItemStatus.Completed);

            ctx.AddRange(a, b, c);

            ctx.SaveChanges();

            a.Created.Should().NotBe(default);
            b.Created.Should().NotBe(default);
            c.Created.Should().NotBe(default);
        }

        [Fact]
        public async Task SaveChanges_Should_Only_Set_For_Added_State()
        {
            await using var ctx = CreateContext();

            var a = new TaskItem("title F1", "desc F1", TaskItemStatus.NotStarted);
            var b = new TaskItem("title F2", "desc F2", TaskItemStatus.Completed);

            ctx.AddRange(a, b);
            await ctx.SaveChangesAsync();

            var createdA = a.Created;
            var createdB = b.Created;

            a.UpdateDetails("title F1 updated", "desc F1 updated");
            ctx.Update(a);

            await ctx.SaveChangesAsync();

            a.Created.Should().Be(createdA);
            b.Created.Should().Be(createdB);
        }
    }
}
