using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;
using TaskManagement.Infrastructure.Database;
using TaskManagement.Infrastructure.Extensions;

namespace TaskManagement.Infrastructure.Tasks.Repositories
{

    /// <summary>
    /// Entity Framework Core repository for TaskItem persistence.
    /// Provides CRUD operations and filtered, ordered, paginated queries
    /// while isolating the domain from data access implementation details.
    /// </summary>
    internal class TaskRepository : ITaskRepository
    {
        private readonly TaskManagementContext _context;
        private readonly Dictionary<TaskOrdering, LambdaExpression> _orderExpressions;

        public TaskRepository(TaskManagementContext context)
        {
            _context = context;
            _orderExpressions = new Dictionary<TaskOrdering, LambdaExpression>
            {
                { TaskOrdering.Title, (Expression<Func<TaskItem, string>>)(t => t.Title) },
                { TaskOrdering.Status, (Expression<Func<TaskItem, TaskItemStatus>>)(t => t.Status) },
                { TaskOrdering.Description, (Expression<Func<TaskItem, string?>>)(t => t.Description) },
                { TaskOrdering.Created, (Expression<Func<TaskItem, DateTime>>)(t => t.Created) },
            };
        }

        public async Task<TaskItem> AddTask(TaskItem taskItem, CancellationToken cancellationToken)
        {
            _context.Tasks.Add(taskItem);
            await _context.SaveChangesAsync(cancellationToken);

            return taskItem;
        }

        public async Task<TaskItem> UpdateTask(TaskItem taskItem, CancellationToken cancellationToken)
        {
            _context.Tasks.Update(taskItem);
            await _context.SaveChangesAsync(cancellationToken);

            return taskItem;
        }

        public async Task DeleteTask(TaskItem taskItem, CancellationToken cancellationToken)
        {
            _context.Tasks.Remove(taskItem);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<TaskItem?> GetById(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Tasks
                .SingleOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<PaginatedResult<TaskItem>> GetFiltered(TaskFilter taskFilter, CancellationToken cancellationToken)
        {
            var query = _context.Tasks
                .AsQueryable()
                .AsNoTracking();

            if (!string.IsNullOrEmpty(taskFilter.SearchTerm))
            {
                query = query
                    .Where(t => t.Title.ToLower().Contains(taskFilter.SearchTerm)
                        || t.Description != null && t.Description.ToLower().Contains(taskFilter.SearchTerm));
            }

            if (taskFilter.TaskStatuses.Any())
            {
                query = query
                    .Where(t => taskFilter.TaskStatuses.Contains(t.Status));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var results = await query
                .ApplyOrderings(taskFilter.Orderings, _orderExpressions)
                .Paginate(taskFilter)
                .ToListAsync(cancellationToken);

            return new PaginatedResult<TaskItem>(results, totalCount, taskFilter.Page, taskFilter.PageSize); 
        }
    }
}
