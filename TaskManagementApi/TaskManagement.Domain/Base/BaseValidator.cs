using FluentValidation;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Base
{
    /// <summary>
    /// Base validator that executes FluentValidation rules
    /// and throws a domain-specific exception on validation failure.
    /// </summary>
    /// <typeparam name="T">entity type to validate</typeparam>
    public abstract class BaseValidator<T> : AbstractValidator<T>
    {
        public void ValidateAndThrow(T instance)
        {
            var validationResult = this.Validate(instance);
            if (!validationResult.IsValid)
            {
                throw new ValidatorException(validationResult.Errors);
            }
        }
    }
}
