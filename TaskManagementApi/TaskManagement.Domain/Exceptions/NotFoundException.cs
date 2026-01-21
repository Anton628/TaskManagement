namespace TaskManagement.Domain.Exceptions
{
    /// <summary>
    /// Domain exception that indicates a requested entity
    /// was not found for the given identifier.
    /// </summary>
    public class NotFoundException : DomainException
    {
        public Type EntityType { get; }
        public object EntityId { get; }

        public NotFoundException(Type entityType, object id)
            : base($"{entityType.Name} with Id '{id}' was not found.")
        {
            EntityType = entityType;
            EntityId = id;
        }

        public NotFoundException(Type entityType, object id, Exception innerException)
            : base($"{entityType.Name} with Id '{id}' was not found.", innerException)
        {
            EntityType = entityType;
            EntityId = id;
        }
    }
}
