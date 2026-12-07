using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Queries;
using MediatR;
using System.Security.Claims;

namespace FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Endpoints
{
    public static class GetEnergyExpenditureEndpoint
    {
        public static void MapGetEnergyExpenditureEndpoint(
            this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/fitness-profile/energy-expenditure",
                async (
                    //ClaimsPrincipal user,
                    IMediator mediator,
                    CancellationToken cancellationToken) =>
                {
                    //var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
                   var userIdClaim = "8d5a6c52-7482-471a-8bb5-776ad9c6475f";
                    if (!Guid.TryParse(userIdClaim, out var userId))
                        return Results.Unauthorized();

                    var query = new GetEnergyExpenditureQuery(userId);

                    var response = await mediator.Send(query, cancellationToken);

                    return Results.Json(
                        response,
                        statusCode: response.StatusCode);
                })
                //.RequireAuthorization()
                .WithName("GetEnergyExpenditure")
                .WithTags("Fitness Assessment");
        }
    }
}
