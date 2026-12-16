using System.Diagnostics;

namespace TaskManagerApi.Middleware;

public class TimingAndErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TimingAndErrorHandlingMiddleware> _logger;

    public TimingAndErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<TimingAndErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Headers can only be added before the response starts being sent
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Response-Time-ms"] = stopwatch.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path} (TraceId: {TraceId})",
                context.Request.Method, context.Request.Path, context.TraceIdentifier);

            if (!context.Response.HasStarted)
            {
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "An unexpected error occurred.",
                    traceId = context.TraceIdentifier
                });
            }
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation("{Method} {Path} responded {StatusCode} in {ElapsedMs} ms",
                context.Request.Method, context.Request.Path,
                context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}