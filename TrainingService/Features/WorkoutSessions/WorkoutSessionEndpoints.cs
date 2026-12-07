using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using TrainingService.Features.WorkoutSessions.Cancel;
using TrainingService.Features.WorkoutSessions.Complete;
using TrainingService.Features.WorkoutSessions.Get;
using TrainingService.Features.WorkoutSessions.RecordExercise;
using TrainingService.Features.WorkoutSessions.Start;

namespace TrainingService.Features.WorkoutSessions;

public static class WorkoutSessionEndpoints
{
    public static IEndpointRouteBuilder MapWorkoutSessionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/workout-sessions")
            .WithTags("Workout Sessions")
            .RequireAuthorization();

        group.MapStartWorkoutSession();
        group.MapRecordSessionExercise();
        group.MapCompleteWorkoutSession();
        group.MapCancelWorkoutSession();
        group.MapGetWorkoutSessionDetails();

        return app;
    }
}
