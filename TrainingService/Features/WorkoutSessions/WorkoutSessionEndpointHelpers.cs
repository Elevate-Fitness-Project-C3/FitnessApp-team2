using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TrainingService.Validation;

namespace TrainingService.Features.WorkoutSessions;

internal static class WorkoutSessionEndpointHelpers
{
    // The JWT subject claim carries the user identifier of the authenticated caller
    public static bool TryGetUserId(HttpContext httpContext, out Guid userId)
    {
        var raw = httpContext.User.FindFirstValue("sub")
                  ?? httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(raw, out userId);
    }

    public static async Task<IResult> ExecuteHandledAsync(
        HttpContext httpContext,
        string instance,
        CancellationToken cancellationToken,
        Func<Task<IResult>> action)
    {
        try
        {
            return await action();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return ToProblem(exception, httpContext, instance);
        }
    }

    public static IResult ToProblem(Exception exception, HttpContext httpContext, string instance)
    {
        if (exception is DbUpdateException dbException)
        {
            if (IsUniqueConstraintViolation(dbException))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Conflict",
                    detail: "The request conflicted with an existing workout session state.",
                    instance: instance);
            }

            LogUnexpectedError(httpContext, dbException, instance);
            return GenericServerError(instance);
        }

        switch (exception)
        {
            case KeyNotFoundException e:
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Not Found",
                    detail: e.Message,
                    instance: instance);
            case UnauthorizedAccessException e:
                return Results.Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Forbidden",
                    detail: e.Message,
                    instance: instance);
            case InvalidOperationException e:
                return Results.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Conflict",
                    detail: e.Message,
                    instance: instance);
            case RequestValidationException e:
                return Results.ValidationProblem(
                    e.Errors.ToDictionary(entry => entry.Key, entry => entry.Value));
            default:
                LogUnexpectedError(httpContext, exception, instance);
                return GenericServerError(instance);
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        Exception? current = exception;
        while (current is not null)
        {
            if (current is SqlException sqlException && sqlException.Number is 2601 or 2627)
            {
                return true;
            }

            current = current.InnerException;
        }

        return false;
    }

    private static void LogUnexpectedError(HttpContext httpContext, Exception exception, string instance)
    {
        var logger = httpContext.RequestServices
            .GetService<ILoggerFactory>()
            ?.CreateLogger("TrainingService.WorkoutSessions");

        logger?.LogError(exception, "Unexpected error while handling {Instance}.", instance);
    }

    private static IResult GenericServerError(string instance) =>
        Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Unexpected error",
            detail: "An unexpected error occurred while processing your request.",
            instance: instance);
}
