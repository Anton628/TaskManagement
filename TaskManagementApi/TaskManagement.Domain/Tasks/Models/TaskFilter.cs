using TaskManagement.Domain.Base.Ordering;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tasks.Models
{
    /// <summary>
    /// Defines task-specific filtering, ordering, and pagination criteria
    /// for querying tasks.
    /// </summary>
    public class TaskFilter : PaginatedFilter
    {
        public IReadOnlyCollection<TaskItemStatus> TaskStatuses { get; }
        public string? SearchTerm { get; }
        public IReadOnlyList<Ordering<TaskOrdering>> Orderings { get; }

        
        public TaskFilter(int page, int pageSize, string? searchTerm = null, IEnumerable<TaskItemStatus>? statuses = null, IEnumerable<Ordering<TaskOrdering>>? orderings = null) : base(page, pageSize)
        {
            SearchTerm = searchTerm?.ToLower().Trim();
            TaskStatuses = statuses?.ToList() ?? [];

            Orderings = orderings?.ToList() ?? [];

            if (Orderings.Any(o => o is null)
                || Orderings.GroupBy(o => o.Field).Any(g => g.Count() > 1))
            {
                throw new DomainException("Orderings cannot be null or duplicated in the passed list.");
            }
        }
    }
}
