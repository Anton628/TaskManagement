namespace TaskManagement.API.UseCases.Tasks.CreateTask
{
    public record CreateTaskRequest
    {
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
    }
}
