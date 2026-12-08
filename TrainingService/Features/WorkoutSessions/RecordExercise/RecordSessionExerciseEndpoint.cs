using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Queries;

namespace TrainingService.Features.WorkoutSessions.RecordExercise;

public static class RecordSessionExerciseEndpoint
{
    public static RouteGroupBuilder MapRecordSessionExercise(this RouteGroupBuilder group)
    {
        group.MapPut("/{sessionId:int}/exercises/{workoutExerciseId:int}", async (
            int sessionId,
            int workoutExerciseId,
            [FromBody] RecordSessionExerciseRequest request,
            HttpContext httpContext,
            RecordSessionExerciseOrchestrator orchestrator,
            CancellationToken cancellationToken) =>
        {
            if (!WorkoutSessionEndpointHelpers.TryGetUserId(httpContext, out var userId))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: "The authenticated user identifier is missing or invalid.",
                    instance: $"/api/v1/workout-sessions/{sessionId}/exercises/{workoutExerciseId}");
            }

            var instance = $"/api/v1/workout-sessions/{sessionId}/exercises/{workoutExerciseId}";
            return await WorkoutSessionEndpointHelpers.ExecuteHandledAsync(
                httpContext,
                instance,
                cancellationToken,
                async () =>
                {
                    var recorded = await orchestrator.Execute(
                        userId,
                        sessionId,
                        workoutExerciseId,
                        request.Status,
                        request.CompletedSets,
                        request.TotalReps,
                        request.DurationSeconds,
                        request.WeightKg,
                        cancellationToken);

                    return Results.Ok(recorded);
                });
        })
        .WithName("RecordSessionExercise")
        .WithSummary("Record the performance of a scheduled exercise")
        .WithDescription("Records or updates the performance summary of one scheduled exercise inside an in progress session (TR-U06 / AC 03, AC 06).")
        .Produces<SessionExerciseSummaryDto>(StatusCodes.Status200OK)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        return group;
    }
}

public record RecordSessionExerciseRequest(
    SessionExerciseStatus Status,
    int? CompletedSets,
    int? TotalReps,
    int? DurationSeconds,
    decimal? WeightKg);
