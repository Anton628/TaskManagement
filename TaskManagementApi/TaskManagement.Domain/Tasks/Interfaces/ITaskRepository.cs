using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.Domain.Tasks.Interfaces
{
    public interface ITaskRepository
    {
        /// <summary>
        /// Persists a new task entity to the data store.
        /// </summary>
        /// <param name="taskItem">The task entity to add.</param>
        /// <param name="cancellationToken">Token to observe cancellation requests.</param>
        /// <returns>The persisted task entity.</returns>
        Task<TaskItem> AddTask(TaskItem taskItem, CancellationToken cancellationToken);

        /// <summary>
        /// Updates an existing task entity in the data store.
        /// </summary>
        /// <param name="taskItem">The task entity with updated state.</param>
        /// <param name="cancellationToken">Token to observe cancellation requests.</param>
        /// <returns>The updated task entity.</returns>
        Task<TaskItem> UpdateTask(TaskItem taskItem, CancellationToken cancellationToken);

        /// <summary>
        /// Removes a task entity from the data store.
        /// </summary>
        /// <param name="taskItem">The task entity to remove.</param>
        /// <param name="cancellationToken">Token to observe cancellation requests.</param>
        Task DeleteTask(TaskItem taskItem, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a task entity by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the task.</param>
        /// <param name="cancellationToken">Token to observe cancellation requests.</param>
        /// <returns>The matching task entity if found; otherwise, null.</returns>
        Task<TaskItem?> GetById(Guid id, CancellationToken cancellationToken);

        /// <summary>
        /// Retrieves a paginated, filtered, and ordered set of tasks.
        /// </summary>
        /// <param name="taskFilter">Filtering, ordering, and pagination criteria.</param>
        /// <param name="cancellationToken">Token to observe cancellation requests.</param>
        /// <returns>A paginated result containing the matching tasks.</returns>
        Task<PaginatedResult<TaskItem>> GetFiltered(TaskFilter taskFilter, CancellationToken cancellationToken);
    }
}
