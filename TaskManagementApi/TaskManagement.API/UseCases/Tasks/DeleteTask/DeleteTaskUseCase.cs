using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.DeleteTask
{
    public class DeleteTaskUseCase
    {
        private readonly ITaskRepository _taskRepository;

        public DeleteTaskUseCase(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task DeleteTask(Guid id, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetById(id, cancellationToken)
                ?? throw new NotFoundException(typeof(TaskItem), id);

            await _taskRepository.DeleteTask(task, cancellationToken);
        }
    }
}
