using System.Text.Json;
using Enterprise_Service_Request_Management_System__ESRMS_.ExceptionHandling;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Exceptions;

public sealed class GlobalExceptionHandlerTests
{
    [Theory]
    [InlineData(typeof(DomainException), 400, "Business Rule Violation", "A business rule was violated.")]
    [InlineData(typeof(NotFoundException), 404, "Resource Not Found", "The item was not found.")]
    [InlineData(typeof(ForbiddenException), 403, "Access Denied", "Access is not allowed.")]
    [InlineData(typeof(ConflictException), 409, "Conflict", "The update conflicts with current data.")]
    public async Task TryHandleAsync_ReturnsExpectedProblemDetailsForKnownErrors(
        Type exceptionType,
        int expectedStatus,
        string expectedTitle,
        string expectedDetail)
    {
        var exception = (Exception)Activator.CreateInstance(exceptionType, expectedDetail)!;
        var context = CreateContext();
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(expectedStatus, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType);
        var problem = await ReadProblemDetailsAsync(context);
        Assert.Equal(expectedTitle, problem.Title);
        Assert.Equal(expectedDetail, problem.Detail);
        Assert.Equal("/Requests/42", problem.Instance);
    }

    [Fact]
    public async Task TryHandleAsync_HidesUnexpectedExceptionDetailsFromResponse()
    {
        var context = CreateContext();
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        await handler.TryHandleAsync(
            context,
            new InvalidOperationException("internal database details"),
            CancellationToken.None);

        var problem = await ReadProblemDetailsAsync(context);

        Assert.Equal(500, context.Response.StatusCode);
        Assert.Equal("Internal Server Error", problem.Title);
        Assert.Equal("An unexpected error occurred.", problem.Detail);
        Assert.DoesNotContain("internal database details", problem.Detail);
        Assert.True(problem.Extensions.ContainsKey("traceId"));
    }

    [Fact]
    public async Task TryHandleAsync_MapsConcurrencyFailureToConflict()
    {
        var context = CreateContext();
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        await handler.TryHandleAsync(
            context,
            new DbUpdateConcurrencyException("Sensitive provider message"),
            CancellationToken.None);

        var problem = await ReadProblemDetailsAsync(context);

        Assert.Equal(409, context.Response.StatusCode);
        Assert.Equal("Concurrency Conflict", problem.Title);
        Assert.Equal("The record has been modified. Refresh and try again.", problem.Detail);
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/Requests/42";
        context.TraceIdentifier = "test-trace-id";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<ProblemDetails> ReadProblemDetailsAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return (await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body))!;
    }
}
