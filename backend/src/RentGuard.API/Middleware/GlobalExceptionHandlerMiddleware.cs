using System.Net;
using System.Text.Json;
using RentGuard.Application.Common.Exceptions;
using RentGuard.Shared.Wrappers;

namespace RentGuard.API.Middleware;

/// <summary>
/// Global exception handler middleware.
/// Catches all unhandled exceptions and returns standardized ApiResponse.
/// Prevents stack traces from leaking to clients in production.
/// </summary>
public sealed class GlobalExceptionHandlerMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionHandlerMiddleware> logger,
    IHostEnvironment environment)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;

        logger.LogError(exception,
            "Unhandled exception. TraceId: {TraceId}, Path: {Path}",
            traceId, context.Request.Path);

        var (statusCode, response) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                ApiResponse<object>.Fail(
                    "Validation failed.",
                    (int)HttpStatusCode.BadRequest,
                    validationEx.Errors.SelectMany(e => e.Value).ToList())),

            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                ApiResponse<object>.Fail(notFoundEx.Message, (int)HttpStatusCode.NotFound)),

            ForbiddenAccessException forbiddenEx => (
                HttpStatusCode.Forbidden,
                ApiResponse<object>.Fail(forbiddenEx.Message, (int)HttpStatusCode.Forbidden)),

            BusinessException businessEx => (
                HttpStatusCode.UnprocessableEntity,
                ApiResponse<object>.Fail(businessEx.Message, (int)HttpStatusCode.UnprocessableEntity)),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                ApiResponse<object>.Fail("Unauthorized access.", (int)HttpStatusCode.Unauthorized)),

            _ => (
                HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail(
                    environment.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error occurred. Please try again later.",
                    (int)HttpStatusCode.InternalServerError))
        };

        response.TraceId = traceId;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}

/// <summary>
/// Extension method for clean middleware registration.
/// </summary>
public static class GlobalExceptionHandlerMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app) =>
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
}
