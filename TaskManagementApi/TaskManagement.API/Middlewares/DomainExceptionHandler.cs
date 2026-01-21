using Microsoft.AspNetCore.Diagnostics;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.API.Middlewares
{
    /// <summary>
    /// Centralized API exception handler that maps domain and validation exceptions
    /// to appropriate HTTP responses and logs errors consistently.
    /// </summary>
    public sealed class DomainExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<DomainExceptionHandler> _logger;

        public DomainExceptionHandler(
            ILogger<DomainExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode;
            var errorObject = new Error
            {
                Message = exception.Message
            };

            switch (exception)
            {
                case ValidatorException vex:
                    {
                        statusCode = StatusCodes.Status400BadRequest;
                        errorObject.Details = vex.Errors;

                        _logger.LogError(exception, "Validation failed ({Count} errors).", vex.Errors.Count);
                        break;
                    }

                case NotFoundException nfe:
                    {
                        statusCode = StatusCodes.Status404NotFound;

                        _logger.LogError(exception, "{Entity} with id {Id} not found.", nfe.EntityType.Name, nfe.EntityId);
                        break;
                    }

                case DomainException de:
                    {
                        statusCode = StatusCodes.Status400BadRequest;

                        _logger.LogError(exception, "Domain error: {Message}", de.Message);
                        break;
                    }

                default:
                    {
                        statusCode = StatusCodes.Status500InternalServerError;

                        _logger.LogError(exception, "Unhandled exception.");
                        break;
                    }
            }

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(errorObject, cancellationToken);

            return true;
        }

        public record Error
        {
            public required string Message { get; init; }

            public object? Details { get; set; } 
        }
    }
}
