using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.UpdateTask
{
    public class UpdateTaskUseCase
    {
        private readonly ITaskRepository _taskRepository;

        public UpdateTaskUseCase(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskItem> UpdateTask(UpdateTaskRequest request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetById(request.Id, cancellationToken)
                ?? throw new NotFoundException(typeof(TaskItem), request.Id);

            task.UpdateDetails(request.Title, request.Description);
            await _taskRepository.UpdateTask(task, cancellationToken);

            return task;
        }
    }
}
