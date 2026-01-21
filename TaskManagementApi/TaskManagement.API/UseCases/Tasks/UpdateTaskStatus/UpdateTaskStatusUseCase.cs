using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.UpdateTaskStatus
{
    public class UpdateTaskStatusUseCase
    {
        private readonly ITaskRepository _taskRepository;

        public UpdateTaskStatusUseCase(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task UpdateTask(UpdateTaskStatusRequest request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetById(request.Id, cancellationToken)
                ?? throw new NotFoundException(typeof(TaskItem), request.Id);

            task.UpdateStatus(request.Status);
            await _taskRepository.UpdateTask(task, cancellationToken);
        }
    }
}
