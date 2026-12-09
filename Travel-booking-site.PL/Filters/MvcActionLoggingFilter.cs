using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Travel_booking_site.PL.Filters;

public sealed class MvcActionLoggingFilter(ILogger<MvcActionLoggingFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var routeValues = context.ActionDescriptor.RouteValues;
        routeValues.TryGetValue("controller", out var controller);
        routeValues.TryGetValue("action", out var action);

        var stopwatch = Stopwatch.StartNew();
        logger.LogInformation("Executing MVC action {Controller}.{Action}", controller, action);

        try
        {
            var result = await next();
            if (result.Exception is { } actionException)
            {
                logger.LogError(
                    actionException,
                    "MVC action {Controller}.{Action} failed after {ElapsedMilliseconds} ms",
                    controller,
                    action,
                    stopwatch.ElapsedMilliseconds);
            }

            logger.LogInformation(
                "Executed MVC action {Controller}.{Action} with status {StatusCode} in {ElapsedMilliseconds} ms",
                controller,
                action,
                context.HttpContext.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "MVC action {Controller}.{Action} threw after {ElapsedMilliseconds} ms",
                controller,
                action,
                stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
