using System.Text.Json.Serialization;

namespace TaskManagement.API.UseCases.Tasks.UpdateTask
{
    public record UpdateTaskRequest
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
    }
}
