using FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.Queries;
using MediatR;
using System.Security.Claims;

namespace FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.Endpoints
{
    public static class GetUserTrainingProfileEndpoint
    {
        public static IEndpointRouteBuilder MapGetUserTrainingProfileEndpoint(
            this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/fitness-profile/me", async (
                ClaimsPrincipal user,
                IMediator sender,
                CancellationToken cancellationToken) =>
            {
                var userIdValue = user.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userIdValue, out var userId) || userId == Guid.Empty)
                    return Results.Unauthorized();

                var response = await sender.Send(
                    new GetUserTrainingProfileQuery(userId),
                    cancellationToken);

                return Results.Json(
                    response,
                    statusCode: response.StatusCode);

            })
            .RequireAuthorization()
            .WithName("GetUserTrainingProfile")
            .WithTags("Training Service");

            return app;
        }
    }
}
