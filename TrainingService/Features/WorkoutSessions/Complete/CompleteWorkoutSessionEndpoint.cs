using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TrainingService.Features.WorkoutSessions.Queries;

namespace TrainingService.Features.WorkoutSessions.Complete;

public static class CompleteWorkoutSessionEndpoint
{
    public static RouteGroupBuilder MapCompleteWorkoutSession(this RouteGroupBuilder group)
    {
        group.MapPost("/{sessionId:int}/complete", async (
            int sessionId,
            [FromBody] CompleteWorkoutSessionRequest request,
            HttpContext httpContext,
            CompleteWorkoutSessionOrchestrator orchestrator,
            CancellationToken cancellationToken) =>
        {
            if (!WorkoutSessionEndpointHelpers.TryGetUserId(httpContext, out var userId))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: "The authenticated user identifier is missing or invalid.",
                    instance: $"/api/v1/workout-sessions/{sessionId}/complete");
            }

            var instance = $"/api/v1/workout-sessions/{sessionId}/complete";
            return await WorkoutSessionEndpointHelpers.ExecuteHandledAsync(
                httpContext,
                instance,
                cancellationToken,
                async () =>
                {
                    var session = await orchestrator.Execute(
                        userId,
                        sessionId,
                        request.ConfirmFinish,
                        cancellationToken);

                    return Results.Ok(session);
                });
        })
        .WithName("CompleteWorkoutSession")
        .WithSummary("Complete a workout session")
        .WithDescription("Completes an in progress session when the finish is confirmed and at least one exercise was performed (TR-U06 / AC 04, AC 05, AC 06).")
        .Produces<WorkoutSessionDetailsDto>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        return group;
    }
}

public record CompleteWorkoutSessionRequest(bool ConfirmFinish);
