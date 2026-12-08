using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using TrainingService.Validation;
using TrainingService.Features.TrainingPrograms.Selection.Exceptions;

namespace TrainingService.Features.WorkoutSessions;

internal static class WorkoutSessionEndpointHelpers
{
    // The JWT subject claim carries the user identifier of the authenticated caller
    public static bool TryGetUserId(HttpContext httpContext, out Guid userId)
    {
        var raw = httpContext.User.FindFirstValue("sub")
                  ?? httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(raw, out userId) && userId != Guid.Empty;
    }

    public static IResult ToProblem(Exception exception, string instance)
    {
        return exception switch
        {
            ProgramNotEligibleException e => Results.Problem(
                statusCode: e.StatusCode,
                title: e.Title,
                detail: e.Message,
                instance: instance),
            KeyNotFoundException e => Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Not Found",
                detail: e.Message,
                instance: instance),
            UnauthorizedAccessException e => Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: e.Message,
                instance: instance),
            InvalidOperationException e => Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: e.Message,
                instance: instance),
            RequestValidationException e => Results.ValidationProblem(
                e.Errors.ToDictionary(entry => entry.Key, entry => entry.Value)),
            DbUpdateException e => Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: e.Message,
                instance: instance),
            _ => Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unexpected error",
                detail: exception.Message,
                instance: instance)
        };
    }
}
