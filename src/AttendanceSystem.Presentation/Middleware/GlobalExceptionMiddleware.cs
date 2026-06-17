using AttendanceSystem.Application.Common;
using AttendanceSystem.Domain.Exceptions;
using FluentValidation;
using System.Net;

namespace AttendanceSystem.Presentation.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await HandleAsync(context, ex);
        }
    }

    private static async Task HandleAsync(HttpContext context, Exception ex)
    {
        var (status, payload) = ex switch
        {
            ValidationException validation => (HttpStatusCode.BadRequest, ApiResponse<object>.Fail("Validation failed", validation.Errors.Select(x => x.ErrorMessage).Distinct().ToList())),
            NotFoundException notFound => (HttpStatusCode.NotFound, ApiResponse<object>.Fail(notFound.Message)),
            ConflictException conflict => (HttpStatusCode.Conflict, ApiResponse<object>.Fail(conflict.Message)),
            DomainException domain => (HttpStatusCode.BadRequest, ApiResponse<object>.Fail(domain.Message)),
            _ => (HttpStatusCode.InternalServerError, ApiResponse<object>.Fail("An unexpected error occurred."))
        };

        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(payload);
    }
}
