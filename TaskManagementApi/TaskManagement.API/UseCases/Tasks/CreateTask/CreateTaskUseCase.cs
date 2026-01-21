using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.CreateTask
{
    public class CreateTaskUseCase
    {
        private readonly ITaskRepository _taskRepository;

        public CreateTaskUseCase(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskItem> CreateTask(CreateTaskRequest request, CancellationToken cancellationToken)
        {
            var task = new TaskItem(request.Title, request.Description, TaskItemStatus.NotStarted);

            await _taskRepository.AddTask(task, cancellationToken);

            return task;
        }
    }
}
