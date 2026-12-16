using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace TaskManagerApi.Filters;

public class AuditActionFilter : IAsyncActionFilter
{
    private static readonly HashSet<string> AuditedMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "POST", "PUT", "PATCH", "DELETE"
    };

    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var request = context.HttpContext.Request;

        // Only audit operations that change data
        if (!AuditedMethods.Contains(request.Method))
        {
            await next();
            return;
        }

        var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
        var action = $"{context.ActionDescriptor.RouteValues["controller"]}.{context.ActionDescriptor.RouteValues["action"]}";

        // Runs the action itself
        var executed = await next();

        if (executed.Exception is not null)
        {
            _logger.LogWarning("AUDIT | User: {UserId} | {Method} {Path} | Action: {Action} | Result: FAILED ({ExceptionType})",
                userId, request.Method, request.Path, action, executed.Exception.GetType().Name);
            return; // the exception continues up to the middleware
        }

        var statusCode = executed.Result is IStatusCodeActionResult { StatusCode: not null } result
            ? result.StatusCode
            : context.HttpContext.Response.StatusCode;

        _logger.LogInformation("AUDIT | User: {UserId} | {Method} {Path} | Action: {Action} | Status: {StatusCode} | At: {Timestamp:O}",
            userId, request.Method, request.Path, action, statusCode, DateTime.UtcNow);
    }
}