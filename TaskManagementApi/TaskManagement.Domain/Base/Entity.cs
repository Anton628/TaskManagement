namespace TaskManagement.Domain.Base
{
    /// <summary>
    /// Base domain entity that provides common identity and lifecycle behavior
    /// shared by all domain entities.
    /// </summary>
    public abstract class Entity
    {
        public Guid Id { get; private set; }

        public DateTime Created { get; private set; }

        public void SetCreatedDate()
        {
            Created = DateTime.UtcNow;
        }
    }
}
