using FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.Queries;
using MediatR;
using System.Security.Claims;

namespace FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.Endpoints
{
    public static class GetBodyMetricsEndpoint
    {
        
            public static void MapGetBodyMetricsEndpoint(this IEndpointRouteBuilder app)
            {
                app.MapGet("/api/fitness-profile/body-metrics", async (
                    //ClaimsPrincipal user,
                    IMediator mediator,
                    CancellationToken cancellationToken=default) =>
                {
                    //var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var userIdClaim = "8d5a8c52-7482-471a-8bb5-776ad9c6475f";
                    if (!Guid.TryParse(userIdClaim, out var userId))
                        return Results.Unauthorized();

                    var query = new GetBodyMetricsQuery
                    {
                        UserId = userId
                    };

                    var response = await mediator.Send(query,cancellationToken);

                    return Results.Json(response, statusCode: response.StatusCode);
                })
                //.RequireAuthorization()
                .WithName("GetBodyMetrics")
                .WithTags("Fitness Assessment");
            }
        }
}
