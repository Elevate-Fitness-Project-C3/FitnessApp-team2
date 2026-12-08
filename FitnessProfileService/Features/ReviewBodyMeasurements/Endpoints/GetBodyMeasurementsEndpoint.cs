using FitnessProfileService.Features.ReviewBodyMeasurements.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitnessProfileService.Features.ReviewBodyMeasurements.Endpoints
{
    public static class GetBodyMeasurementsEndpoint
    {
        public static IEndpointRouteBuilder MapGetBodyMeasurementsEndpoint(
       this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/fitness-profile/measurements",
                async (
                    ClaimsPrincipal user,
                    IMediator mediator,
                    [FromQuery] int pageNumber = 1,
                    [FromQuery] int pageSize = 10 ,
                    CancellationToken cancellationToken = default
                 )=>
                {
                    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (!Guid.TryParse(userIdClaim, out var userId) || userId == Guid.Empty)
                    {
                        return Results.Unauthorized();
                    }

                    var query = new GetBodyMeasurementsQuery(
                        userId,
                        pageNumber,
                        pageSize
                    );

                    var result = await mediator.Send(query,cancellationToken);

                    return Results.Json(
                        result,
                        statusCode: result.StatusCode
                    );
                })
                .RequireAuthorization()
                .WithName("GetBodyMeasurements")
                .WithTags("Body Measurements");

            return app;
        }
    }
}
