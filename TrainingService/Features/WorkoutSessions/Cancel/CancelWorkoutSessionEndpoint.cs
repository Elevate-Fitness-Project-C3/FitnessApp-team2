using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TrainingService.Features.WorkoutSessions.Queries;

namespace TrainingService.Features.WorkoutSessions.Cancel;

public static class CancelWorkoutSessionEndpoint
{
    public static RouteGroupBuilder MapCancelWorkoutSession(this RouteGroupBuilder group)
    {
        group.MapPost("/{sessionId:int}/cancel", async (
            int sessionId,
            HttpContext httpContext,
            CancelWorkoutSessionOrchestrator orchestrator,
            CancellationToken cancellationToken) =>
        {
            if (!WorkoutSessionEndpointHelpers.TryGetUserId(httpContext, out var userId))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: "The authenticated user identifier is missing or invalid.",
                    instance: $"/api/v1/workout-sessions/{sessionId}/cancel");
            }

            var instance = $"/api/v1/workout-sessions/{sessionId}/cancel";
            return await WorkoutSessionEndpointHelpers.ExecuteHandledAsync(
                httpContext,
                instance,
                cancellationToken,
                async () =>
                {
                    var session = await orchestrator.Execute(
                        userId,
                        sessionId,
                        cancellationToken);

                    return Results.Ok(session);
                });
        })
        .WithName("CancelWorkoutSession")
        .WithSummary("Cancel a workout session")
        .WithDescription("Cancels an in progress session. A canceled session never counts as a completed workout (TR-U06 / AC 04, AC 06).")
        .Produces<WorkoutSessionDetailsDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        return group;
    }
}
