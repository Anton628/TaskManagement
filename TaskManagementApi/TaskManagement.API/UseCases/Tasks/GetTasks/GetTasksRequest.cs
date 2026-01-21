using TaskManagement.Domain.Base.Ordering;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.GetTasks
{
    public record GetTasksRequest
    {
        public string? SearchTerm { get; init; }

        public int Page { get; init; }

        public int PageSize { get; init; }

        public IReadOnlyCollection<TaskItemStatus>? Statuses { get; init; } = [];

        public IReadOnlyCollection<Ordering<TaskOrdering>>? Orderings { get; init; } = [];
    }
}
