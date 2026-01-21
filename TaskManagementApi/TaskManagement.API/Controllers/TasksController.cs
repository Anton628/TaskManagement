using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.UseCases.Tasks.CreateTask;
using TaskManagement.API.UseCases.Tasks.DeleteTask;
using TaskManagement.API.UseCases.Tasks.GetSingleTask;
using TaskManagement.API.UseCases.Tasks.GetTasks;
using TaskManagement.API.UseCases.Tasks.UpdateTask;
using TaskManagement.API.UseCases.Tasks.UpdateTaskStatus;
using TaskManagement.Domain.Base.Pagination;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public sealed class TasksController : ControllerBase
    {
        [HttpPost("filter")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(PaginatedResult<TaskItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PaginatedResult<TaskItem>>> SearchTasks(
            [FromBody] GetTasksRequest request,
            [FromServices] GetTasksUseCase useCase,
            CancellationToken cancellationToken)
        {
            var result = await useCase.GetTasks(request, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:guid}", Name = nameof(GetTaskById))]
        [ProducesResponseType(typeof(TaskItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskItem>> GetTaskById(
            [FromRoute] Guid id,
            [FromServices] GetSingleTaskUseCase useCase,
            CancellationToken cancellationToken)
        {
            var task = await useCase.GetTask(id, cancellationToken);
            return Ok(task);
        }

        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(TaskItem), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskItem>> CreateTask(
            [FromBody] CreateTaskRequest request,
            [FromServices] CreateTaskUseCase useCase,
            CancellationToken cancellationToken)
        {
            var created = await useCase.CreateTask(request, cancellationToken);
            return CreatedAtRoute(nameof(GetTaskById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(TaskItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskItem>> UpdateTask(
            [FromRoute] Guid id,
            [FromBody] UpdateTaskRequest request,
            [FromServices] UpdateTaskUseCase useCase,
            CancellationToken cancellationToken)
        {
            request.Id = id;
            var updated = await useCase.UpdateTask(request, cancellationToken);
            return Ok(updated);
        }

        [HttpPatch("{id:guid}/status")]
        [Consumes("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateTaskStatus(
            [FromRoute] Guid id,
            [FromBody] UpdateTaskStatusRequest request,
            [FromServices] UpdateTaskStatusUseCase useCase,
            CancellationToken cancellationToken)
        {
            request.Id = id;
            await useCase.UpdateTask(request, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTask(
            [FromRoute] Guid id,
            [FromServices] DeleteTaskUseCase useCase,
            CancellationToken cancellationToken)
        {
            await useCase.DeleteTask(id, cancellationToken);
            return NoContent();
        }
    }
}
