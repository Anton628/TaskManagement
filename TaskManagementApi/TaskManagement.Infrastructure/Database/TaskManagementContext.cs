using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Base;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Infrastructure.Database
{

    /// <summary>
    /// Entity Framework Core DbContext that manages task-related entities,
    /// applies entity configurations, and enforces persistence-level behaviors
    /// such as automatically setting creation timestamps.
    /// </summary>
    internal class TaskManagementContext : DbContext
    {
        public TaskManagementContext(DbContextOptions<TaskManagementContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskManagementContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges() 
        { 
            SetCreatedDates(); 
            return base.SaveChanges(); 
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) 
        { 
            SetCreatedDates(); 
            return await base.SaveChangesAsync(cancellationToken); 
        }

        private void SetCreatedDates()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added && e.Entity is Entity);
            foreach (var entry in entries)
            {
                (entry.Entity as Entity)!.SetCreatedDate();
            }
        }
    }
}
