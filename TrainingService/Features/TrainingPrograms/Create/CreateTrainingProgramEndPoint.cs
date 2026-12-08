using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Features.TrainingPrograms.DTOs;
using TrainingService.Features.TrainingPrograms.Get;
using TrainingService.Features.TrainingPrograms.Recommendations.DTOs;
using TrainingService.Features.TrainingPrograms.Recommendations.Exceptions;
using TrainingService.Features.TrainingPrograms.Recommendations.Orchestrators;
using TrainingService.Features.TrainingPrograms.Selection.DTOs;
using TrainingService.Features.TrainingPrograms.Selection.Commands;
using TrainingService.Features.TrainingPrograms.Selection.Exceptions;
using TrainingService.Features.TrainingPrograms.Selection.Orchestrators;
using TrainingService.TrainingProgram.Commands;
using TrainingService.Validation;

namespace TrainingService.TrainingProgram.EndPoints
{
    public static class CreateTrainingProgramEndPoint
    {
        public static void MapCreateTrainingProgramEndPoint(this IEndpointRouteBuilder app)
        {
            var groupV1 = app.MapGroup("/api/v1/training-programs")
                .WithTags("TrainingPrograms");

            var groupLegacy = app.MapGroup("/api/trainingPrograms")
                .WithTags("TrainingPrograms");

            // Register routes for both /api/v1/training-programs and /api/trainingPrograms
            MapRoutes(groupV1);
            MapRoutes(groupLegacy);
        }

        private static void MapRoutes(RouteGroupBuilder group)
        {
            // POST - Create Training Program (Admin only, starts as Draft)
            group.MapPost("", async ([FromBody] CreateTrainingProgramCommand command, IMediator mediator) =>
            {
                try
                {
                    var trainingProgramId = await mediator.Send(command);
                    return Results.Created($"/api/v1/training-programs/{trainingProgramId}", trainingProgramId);
                }
                catch (RequestValidationException exception)
                {
                    return Results.ValidationProblem(exception.Errors);
                }
            })
            .WithName($"CreateTrainingProgram_{group.GetHashCode()}")
            .RequireAuthorization("AdminOnly")
            .Produces<int>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

            // GET - Browse Published Training Programs Catalog (Public / AllowAnonymous, TR-U01 / AC 01 & AC 04)
            group.MapGet("", async (
                [FromQuery] string? goal,
                [FromQuery] string? level,
                [FromQuery] string? accessTier,
                [FromQuery] string? tier,
                [FromQuery] string? search,
                HttpContext httpContext,
                IMediator mediator) =>
            {
                var programs = await mediator.Send(new GetPublishedProgramsQuery(
                    goal,
                    level,
                    accessTier ?? tier,
                    search,
                    HasPremiumAccess(httpContext)));

                return Results.Ok(programs);
            })
            .WithName($"GetPublishedTrainingPrograms_{group.GetHashCode()}")
            .AllowAnonymous()
            .Produces<List<PublishedProgramDTO>>(StatusCodes.Status200OK);

            // GET /recommendations - Receive Personalized Program Recommendations (TR-U02)
            group.MapGet("recommendations", async (
                HttpContext httpContext,
                GetProgramRecommendationsOrchestrator orchestrator,
                CancellationToken cancellationToken) =>
            {
                try
                {
                    var recommendations = await orchestrator.Execute(
                        HasPremiumAccess(httpContext),
                        cancellationToken);

                    return Results.Ok(recommendations);
                }
                catch (UnauthorizedAccessException)
                {
                    return Results.Unauthorized();
                }
                catch (IncompleteOnboardingException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status422UnprocessableEntity,
                        title: "Onboarding Incomplete",
                        detail: exception.Message,
                        extensions: new Dictionary<string, object?>
                        {
                            ["onboardingRequired"] = true,
                            ["missingFields"] = exception.MissingFields
                        });
                }
                catch (FitnessProfileUnavailableException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status503ServiceUnavailable,
                        title: "Fitness Profile Service Unavailable",
                        detail: exception.Message);
                }
            })
            .WithName($"GetProgramRecommendations_{group.GetHashCode()}")
            .RequireAuthorization()
            .Produces<ProgramRecommendationsResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)
            .Produces<ProblemDetails>(StatusCodes.Status503ServiceUnavailable);

            // GET /{id}/selection-preview - Preview program compatibility and eligibility
            group.MapGet("{id:int}/selection-preview", async (
                int id,
                HttpContext httpContext,
                SelectProgramOrchestrator orchestrator,
                CancellationToken cancellationToken) =>
            {
                if (!TryGetUserId(httpContext, out var userId))
                {
                    return Results.Unauthorized();
                }

                try
                {
                    var preview = await orchestrator.PreviewAsync(userId, id, cancellationToken);
                    return Results.Ok(preview);
                }
                catch (UnauthorizedAccessException)
                {
                    return Results.Unauthorized();
                }
                catch (KeyNotFoundException exception)
                {
                    return Results.NotFound(new ProblemDetails
                    {
                        Title = "Not Found",
                        Detail = exception.Message,
                        Status = StatusCodes.Status404NotFound
                    });
                }
                catch (IncompleteOnboardingException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status422UnprocessableEntity,
                        title: "Onboarding Incomplete",
                        detail: exception.Message,
                        extensions: new Dictionary<string, object?>
                        {
                            ["onboardingRequired"] = true,
                            ["missingFields"] = exception.MissingFields
                        });
                }
                catch (FitnessProfileUnavailableException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status503ServiceUnavailable,
                        title: "Fitness Profile Service Unavailable",
                        detail: exception.Message);
                }
            })
            .WithName($"PreviewProgramSelection_{group.GetHashCode()}")
            .RequireAuthorization()
            .Produces<ProgramSelectionPreviewDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)
            .Produces<ProblemDetails>(StatusCodes.Status503ServiceUnavailable);

            // POST /{id}/select - Select a published program with explicit warning confirmation when needed (TR-U03)
            group.MapPost("{id:int}/select", async (
                int id,
                [FromBody] SelectProgramRequest? request,
                HttpContext httpContext,
                SelectProgramOrchestrator orchestrator,
                CancellationToken cancellationToken) =>
            {
                if (!TryGetUserId(httpContext, out var userId))
                {
                    return Results.Unauthorized();
                }

                try
                {
                    var result = await orchestrator.SelectAsync(
                        userId,
                        id,
                        request?.ConfirmWarnings ?? false,
                        cancellationToken);

                    return Results.Ok(result);
                }
                catch (UnauthorizedAccessException)
                {
                    return Results.Unauthorized();
                }
                catch (KeyNotFoundException exception)
                {
                    return Results.NotFound(new ProblemDetails
                    {
                        Title = "Not Found",
                        Detail = exception.Message,
                        Status = StatusCodes.Status404NotFound
                    });
                }
                catch (ProgramNotEligibleException exception)
                {
                    return Results.Problem(
                        statusCode: exception.StatusCode,
                        title: exception.Title,
                        detail: exception.Message);
                }
                catch (WarningConfirmationRequiredException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status409Conflict,
                        title: "Compatibility Confirmation Required",
                        detail: exception.Message,
                        extensions: new Dictionary<string, object?>
                        {
                            ["requiresConfirmation"] = true,
                            ["warnings"] = exception.Warnings
                        });
                }
                catch (IncompleteOnboardingException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status422UnprocessableEntity,
                        title: "Onboarding Incomplete",
                        detail: exception.Message,
                        extensions: new Dictionary<string, object?>
                        {
                            ["onboardingRequired"] = true,
                            ["missingFields"] = exception.MissingFields
                        });
                }
                catch (FitnessProfileUnavailableException exception)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status503ServiceUnavailable,
                        title: "Fitness Profile Service Unavailable",
                        detail: exception.Message);
                }
            })
            .WithName($"SelectTrainingProgram_{group.GetHashCode()}")
            .RequireAuthorization()
            .Produces<ProgramSelectionResultDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
            .Produces<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)
            .Produces<ProblemDetails>(StatusCodes.Status503ServiceUnavailable);

            // POST /active/stop - stop the caller's current attempt without deleting history (TR-U04).
            group.MapPost("active/stop", async (
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                if (!TryGetUserId(httpContext, out var userId))
                    return Results.Unauthorized();

                try
                {
                    var stopped = await mediator.Send(new StopActiveUserProgramCommand(userId), cancellationToken);
                    return stopped
                        ? Results.NoContent()
                        : Results.NotFound(new ProblemDetails
                        {
                            Title = "No Active Program",
                            Status = StatusCodes.Status404NotFound,
                            Detail = "You do not have an active training program."
                        });
                }
                catch (ProgramNotEligibleException exception)
                {
                    return Results.Problem(statusCode: exception.StatusCode,
                        title: exception.Title, detail: exception.Message);
                }
            })
            .WithName($"StopActiveTrainingProgram_{group.GetHashCode()}")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict);

            // GET /{id} - View Published Training Program Details and Ordered Schedule (Public / AllowAnonymous, TR-U01 / AC 02 & AC 03)
            group.MapGet("{id:int}", async (int id, HttpContext httpContext, IMediator mediator) =>
            {
                var program = await mediator.Send(new GetPublishedProgramByIdQuery(id, HasPremiumAccess(httpContext)));

                if (program == null)
                {
                    return Results.NotFound(new ProblemDetails
                    {
                        Title = "Not Found",
                        Detail = $"Published training program with ID '{id}' was not found.",
                        Status = StatusCodes.Status404NotFound
                    });
                }

                return Results.Ok(program);
            })
            .WithName($"GetPublishedTrainingProgramById_{group.GetHashCode()}")
            .AllowAnonymous()
            .Produces<PublishedProgramDetailsDTO>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound);
        }

        private static bool TryGetUserId(HttpContext httpContext, out Guid userId)
        {
            var raw = httpContext.User.FindFirstValue("sub")
                      ?? httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out userId) && userId != Guid.Empty;
        }

        private static bool HasPremiumAccess(HttpContext httpContext)
        {
            return httpContext.User.IsInRole("Premium") ||
                   httpContext.User.IsInRole("Admin") ||
                   httpContext.User.HasClaim(c =>
                       (c.Type == "roles" || c.Type == "role" || c.Type == System.Security.Claims.ClaimTypes.Role) &&
                       (c.Value == "Premium" || c.Value == "Admin"));
        }
    }
}
