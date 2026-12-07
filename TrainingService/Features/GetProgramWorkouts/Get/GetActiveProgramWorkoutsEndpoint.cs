using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace TrainingService.Features.GetProgramWorkouts.Get;

public static class GetActiveProgramWorkoutsEndpoint
{
    public static IEndpointRouteBuilder MapGetActiveProgramWorkoutsEndpoint(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/user-programs/{userId:guid}/active/workouts", async (
            Guid userId,
            GetActiveProgramWorkoutsOrchestrator orchestrator,
            CancellationToken cancellationToken) =>
        {
            var schedule = await orchestrator.Execute(userId, cancellationToken);
            return schedule is null ? Results.NotFound() : Results.Ok(schedule);
        })
        .WithName("GetActiveProgramWorkouts")
        .WithSummary("Get the active program workout schedule and progress for a user");

        return app;
    }
}
