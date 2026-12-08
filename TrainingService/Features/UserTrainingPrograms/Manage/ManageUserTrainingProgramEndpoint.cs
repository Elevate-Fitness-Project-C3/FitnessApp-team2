using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace TrainingService.Features.UserTrainingPrograms.Manage;

public static class ManageUserTrainingProgramEndpoint
{
    public static IEndpointRouteBuilder MapManageUserTrainingProgramEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/user-programs/{userId:guid}", async (
            Guid userId,
            SelectUserTrainingProgramRequest request,
            ManageUserTrainingProgramOrchestrator orchestrator,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await orchestrator.SelectAsync(
                    userId,
                    request.ProgramId,
                    cancellationToken);

                return result.Created
                    ? Results.Created($"/api/user-programs/{result.UserProgramId}", result)
                    : Results.Ok(result);
            }
            catch (KeyNotFoundException exception)
            {
                return Results.NotFound(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return Results.Conflict(new { message = exception.Message });
            }
        })
        .WithName("SelectUserTrainingProgram")
        .WithSummary("Start or switch the user's active training program")



        app.MapDelete("/api/user-programs/{userId:guid}/active", async (
            Guid userId,
            ManageUserTrainingProgramOrchestrator orchestrator,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var result = await orchestrator.StopAsync(userId, cancellationToken);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException exception)
            {
                return Results.NotFound(new { message = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return Results.Conflict(new { message = exception.Message });
            }
        })
        .WithName("StopActiveUserTrainingProgram")
        .WithSummary("Stop the user's active training program");

        return app;
    }
}

public sealed record SelectUserTrainingProgramRequest(int ProgramId);
