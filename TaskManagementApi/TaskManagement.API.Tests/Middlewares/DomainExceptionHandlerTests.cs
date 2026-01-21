using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using TaskManagement.API.Middlewares;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.API.Tests.Middlewares
{
    public class DomainExceptionHandlerTests
    {
        private static DomainExceptionHandler CreateHandler()
            => new(new NullLogger<DomainExceptionHandler>());

        private static DefaultHttpContext NewHttpContext(out MemoryStream body)
        {
            var ctx = new DefaultHttpContext();
            body = new MemoryStream();
            ctx.Response.Body = body;
            return ctx;
        }

        private static async Task<(int StatusCode, string ContentType, string BodyJson)> InvokeAsync(
            Exception ex,
            CancellationToken ct = default)
        {
            var handler = CreateHandler();
            var ctx = NewHttpContext(out var ms);

            var handled = await handler.TryHandleAsync(ctx, ex, ct);
            handled.Should().BeTrue("handler should handle exceptions when response hasn't started");

            ctx.Response.Body.Position = 0;
            using var reader = new StreamReader(ms, leaveOpen: true);
            var json = await reader.ReadToEndAsync();

            return (ctx.Response.StatusCode, ctx.Response.ContentType!, json);
        }

        private sealed record ErrorDto
        {
            [JsonPropertyName("message")]
            public string? Message { get; init; }

            [JsonPropertyName("details")]
            public object? Details { get; init; }
        }

        [Fact]
        public async Task ValidatorException_Should_Return_400_And_Include_Details()
        {
            var failures = new[]
            {
                new ValidationFailure("Title", "Title is required."),
                new ValidationFailure("Page", "Page must be >= 1.")
            };
            var ex = new ValidatorException(failures);

            // Act
            var (status, contentType, body) = await InvokeAsync(ex);

            // Assert
            status.Should().Be(StatusCodes.Status400BadRequest);
            var error = JsonSerializer.Deserialize<ErrorDto>(body);
            error.Should().NotBeNull();
            error!.Message.Should().Be(ex.Message);
            error.Details.Should().NotBeNull();
        }

        [Fact]
        public async Task NotFoundException_Should_Return_404()
        {
            var ex = new NotFoundException(typeof(ErrorDto), id: 42);

            var (status, contentType, body) = await InvokeAsync(ex);

            status.Should().Be(StatusCodes.Status404NotFound);
            var error = JsonSerializer.Deserialize<ErrorDto>(body);
            error!.Message.Should().Be(ex.Message);
            error.Details.Should().BeNull();
        }

        [Fact]
        public async Task DomainException_Should_Return_400()
        {
            var ex = new DomainException("Domain problem happened.");

            var (status, contentType, body) = await InvokeAsync(ex);

            status.Should().Be(StatusCodes.Status400BadRequest);
            var error = JsonSerializer.Deserialize<ErrorDto>(body);
            error!.Message.Should().Be("Domain problem happened.");
            error.Details.Should().BeNull();
        }

        [Fact]
        public async Task Unknown_Exception_Should_Return_500()
        {
            var ex = new InvalidOperationException("Boom!");

            var (status, contentType, body) = await InvokeAsync(ex);

            status.Should().Be(StatusCodes.Status500InternalServerError);
            var error = JsonSerializer.Deserialize<ErrorDto>(body);
            error!.Message.Should().Be("Boom!");
            error.Details.Should().BeNull();
        }
    }
}
