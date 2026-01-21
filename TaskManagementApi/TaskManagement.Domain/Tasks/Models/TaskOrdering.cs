namespace TaskManagement.Domain.Tasks.Models
{
    /// <summary>
    /// Defines the task fields that can be used for sorting
    /// when ordering task query results.
    /// </summary>
    public enum TaskOrdering
    {
        Title,
        Description,
        Status,
        Created
    }
}
