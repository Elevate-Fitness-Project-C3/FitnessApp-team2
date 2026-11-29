using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.Get;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.Orchestrators;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Create
{
    public static class PublishProgramEndPoint
    {
    
            public static void MapTrainingProgramEndpoints(
                this WebApplication app)
            {
                var group = app.MapGroup("/api/training-programs")
                    .WithTags("Training Programs");

                // Validate Program
                group.MapPost("/{programId:int}/validate",
                    async (
                        int programId,
                        [FromServices] ValidateProgramOrchestrator orchestrator,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await orchestrator.Execute(
                            programId,
                            cancellationToken);

                        return result.IsValid
                            ? Results.Ok(result)
                            : Results.BadRequest(result);
                    });

                // Publish Program
                group.MapPost("/{programId:int}/publish",
                    async (
                        int programId,
                        [FromServices] PublishProgramOrchestrator orchestrator,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await orchestrator.Execute(
                            programId,
                            cancellationToken);

                        return result.IsValid
                            ? Results.Ok(result)
                            : Results.BadRequest(result);
                    });

                // Archive Program
                group.MapPatch("/{programId:int}/archive",
                    async (
                        int programId,
                        [FromServices] ArchiveProgramOrchestrator orchestrator,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await orchestrator.Execute(
                            programId,
                            cancellationToken);

                        return result
                            ? Results.Ok("Program archived successfully.")
                            : Results.BadRequest(
                                "Program does not exist or cannot be archived.");
                    });

                // Get Published Programs
                group.MapGet("/catalog",
                    async (
                        IMediator mediator,
                        CancellationToken cancellationToken) =>
                    {
                        var result = await mediator.Send(
                            new GetPublishedProgramsQuery(),
                            cancellationToken);

                        return Results.Ok(result);
                    });
            }
        }
    }

