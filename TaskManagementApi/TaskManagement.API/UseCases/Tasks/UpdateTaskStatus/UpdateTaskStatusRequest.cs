using System.Text.Json.Serialization;
using TaskManagement.Domain.Tasks.Models;

namespace TaskManagement.API.UseCases.Tasks.UpdateTaskStatus
{
    public record UpdateTaskStatusRequest
    {
        [JsonIgnore]
        public Guid Id { get; set; }

        public TaskItemStatus Status { get; init; }
    }
}
