namespace TaskManagement.Domain.Exceptions
{
    /// <summary>
    /// Represents a domain-level exception used to signal
    /// business rule and invariant violations.
    /// </summary>
    public class DomainException : Exception
    {
        public DomainException(string message)
            : base(message) { }

        public DomainException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
