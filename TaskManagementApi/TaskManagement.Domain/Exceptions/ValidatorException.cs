using FluentValidation.Results;

namespace TaskManagement.Domain.Exceptions
{
    /// <summary>
    /// Domain exception that indicates one or more validation errors
    /// occurred while enforcing domain rules.
    /// </summary>
    public class ValidatorException : DomainException
    {
        public IReadOnlyList<ValidationFailure> Errors { get; }

        public ValidatorException(IEnumerable<ValidationFailure> failures)
            : base("Validation failed.")
        {
            Errors = failures.ToList().AsReadOnly();
        }

        public ValidatorException(IEnumerable<ValidationFailure> failures, Exception innerException)
            : base("Validation failed.", innerException)
        {
            Errors = failures.ToList().AsReadOnly();
        }
    }
}
