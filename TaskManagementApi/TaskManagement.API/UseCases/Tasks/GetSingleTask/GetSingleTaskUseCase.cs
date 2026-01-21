using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.GetSingleTask
{
    public class GetSingleTaskUseCase
    {
        private readonly ITaskRepository _taskRepository;

        public GetSingleTaskUseCase(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskItem> GetTask(Guid id, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetById(id, cancellationToken)
                ?? throw new NotFoundException(typeof(TaskItem), id);

            return task;
        }
    }
}
