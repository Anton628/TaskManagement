using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.GetTasks
{
    public class GetTasksUseCase
    {
        private readonly ITaskRepository _taskRepository;

        public GetTasksUseCase(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<PaginatedResult<TaskItem>> GetTasks(GetTasksRequest request, CancellationToken cancellationToken)
        {
            var taskFilter = new TaskFilter(request.Page, request.PageSize, request.SearchTerm, request.Statuses, request.Orderings);

            var result = await _taskRepository.GetFiltered(taskFilter, cancellationToken);
            return result;
        }
    }
}
