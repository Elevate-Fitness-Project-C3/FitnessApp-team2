using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TrainingService.Features.WorkoutSessions.Queries;

namespace TrainingService.Features.WorkoutSessions.Get;

public static class GetWorkoutSessionDetailsEndpoint
{
    public static RouteGroupBuilder MapGetWorkoutSessionDetails(this RouteGroupBuilder group)
    {
        group.MapGet("/{sessionId:int}", async (
            int sessionId,
            HttpContext httpContext,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            if (!WorkoutSessionEndpointHelpers.TryGetUserId(httpContext, out var userId))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: "The authenticated user identifier is missing or invalid.",
                    instance: $"/api/v1/workout-sessions/{sessionId}");
            }

            // Owner scoped projection: a session of another user is not exposed
            var session = await mediator.Send(
                new GetWorkoutSessionDetailsQuery(userId, sessionId),
                cancellationToken);

            if (session is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Not Found",
                    detail: $"Workout session '{sessionId}' was not found.",
                    instance: $"/api/v1/workout-sessions/{sessionId}");
            }

            return Results.Ok(session);
        })
        .WithName("GetWorkoutSessionDetails")
        .WithSummary("Get the details of a workout session")
        .WithDescription("Returns the status, the timestamps and the recorded and remaining exercises of a session owned by the authenticated user (TR-U06).")
        .Produces<WorkoutSessionDetailsDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        return group;
    }
}
