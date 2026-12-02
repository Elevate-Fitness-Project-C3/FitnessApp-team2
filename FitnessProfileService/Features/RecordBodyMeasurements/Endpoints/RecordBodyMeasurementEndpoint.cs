using FitnessProfileService.Features.RecordBodyMeasurements.Commands;
using FitnessProfileService.Features.RecordBodyMeasurements.ViewModels;
using MediatR;
using System.Security.Claims;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Endpoints
{
    public static class RecordBodyMeasurementEndpoint
    {
        public static void MapPostRecordBodyMeasurementEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/fitness-profile/measurements", async (
                RecordBodyMeasurementViewModel request,
                //ClaimsPrincipal user,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                //var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userIdClaim = "8d5a6c52-7482-471a-8bb5-776ad9c6475f";

                if (!Guid.TryParse(userIdClaim, out var userId))
                {
                    return Results.Unauthorized();
                }

                var command = new RecordBodyMeasurementCommand(
                    userId,
                    request.HeightCm,
                    request.WeightKg
                );

                var response = await mediator.Send(command, cancellationToken);

                return Results.Json(
                    response,
                    statusCode: response.StatusCode
                );
            })
            //.RequireAuthorization()
            .WithName("RecordBodyMeasurement")
            .WithTags("Body Measurements");
        }
    }

   
}
