using FitnessProfileService.Features.DeleteBodyMeasurement.Commands;
using MediatR;
using System.Security.Claims;

namespace FitnessProfileService.Features.DeleteBodyMeasurement.Delete
{
    public static class DeleteBodyMeasurementEndpoint
    {
        public static IEndpointRouteBuilder MapDeleteBodyMeasurement(
             IEndpointRouteBuilder app)
        {
            app.MapDelete(
                "/api/fitness-profile/body-measurements/{measurementId:guid}",
                async (
                    Guid measurementId,
                    ClaimsPrincipal user,
                    IMediator mediator) =>
                {
                    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (!Guid.TryParse(userId, out var parsedUserId) || parsedUserId == Guid.Empty)
                        return Results.Unauthorized();

                    var command = new DeleteBodyMeasurementCommand(
                        parsedUserId,
                        measurementId);

                    var result = await mediator.Send(command);

                    return Results.Json(result, statusCode: result.StatusCode);
                })
                .RequireAuthorization()
                .WithTags("Body Measurements")
                .WithName("DeleteBodyMeasurement");

            return app;
        }
    }
}
