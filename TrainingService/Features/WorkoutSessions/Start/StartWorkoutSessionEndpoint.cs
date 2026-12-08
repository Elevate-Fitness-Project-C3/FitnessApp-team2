using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TrainingService.Features.WorkoutSessions.Queries;

namespace TrainingService.Features.WorkoutSessions.Start;

public static class StartWorkoutSessionEndpoint
{
    public static RouteGroupBuilder MapStartWorkoutSession(this RouteGroupBuilder group)
    {
        group.MapPost("/start", async (
            [FromBody] StartWorkoutSessionRequest request,
            HttpContext httpContext,
            StartWorkoutSessionOrchestrator orchestrator,
            CancellationToken cancellationToken) =>
        {
            if (!WorkoutSessionEndpointHelpers.TryGetUserId(httpContext, out var userId))
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: "The authenticated user identifier is missing or invalid.",
                    instance: "/api/v1/workout-sessions/start");
            }

            const string instance = "/api/v1/workout-sessions/start";
            return await WorkoutSessionEndpointHelpers.ExecuteHandledAsync(
                httpContext,
                instance,
                cancellationToken,
                async () =>
                {
                    var outcome = await orchestrator.Execute(
                        userId,
                        request.ProgramWorkoutId,
                        cancellationToken);

                    // AC 02: re-opening the same slot returns the existing session
                    return outcome.AlreadyExisted
                        ? Results.Ok(outcome.Session)
                        : Results.Created($"/api/v1/workout-sessions/{outcome.Session.Id}", outcome.Session);
                });
        })
        .WithName("StartWorkoutSession")
        .WithSummary("Start a scheduled workout session")
        .WithDescription("Opens a workout session for a scheduled slot of the active training program. Re-starting the same slot returns the existing session (TR-U06 / AC 01, AC 02).")
        .Produces<WorkoutSessionDetailsDto>(StatusCodes.Status201Created)
        .Produces<WorkoutSessionDetailsDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        return group;
    }
}

public record StartWorkoutSessionRequest(int ProgramWorkoutId);
