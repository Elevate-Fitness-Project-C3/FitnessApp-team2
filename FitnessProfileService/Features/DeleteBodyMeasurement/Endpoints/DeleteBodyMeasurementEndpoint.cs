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
                    //ClaimsPrincipal user,
                    IMediator mediator) =>
                {
                    //var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                    var userId = "d9c76808-105f-4e42-8dac-77f480f421b1";
                    if (!Guid.TryParse(userId, out var parsedUserId))
                        return Results.Unauthorized();

                    var command = new DeleteBodyMeasurementCommand(
                        parsedUserId,
                        measurementId);

                    var result = await mediator.Send(command);

                    return Results.Json(result, statusCode: result.StatusCode);
                })
                //.RequireAuthorization()
                .WithTags("Body Measurements")
                .WithName("DeleteBodyMeasurement");

            return app;
        }
    }
}
