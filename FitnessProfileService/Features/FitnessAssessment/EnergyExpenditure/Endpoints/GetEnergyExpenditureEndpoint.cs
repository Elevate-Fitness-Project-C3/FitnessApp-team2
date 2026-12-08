using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Queries;
using MediatR;
using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Enums;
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
                    ClaimsPrincipal user,
                    IMediator mediator,
                    CancellationToken cancellationToken) =>
                {
                    var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (!Guid.TryParse(userIdClaim, out var userId) || userId == Guid.Empty)
                        return Results.Unauthorized();

                    var query = new GetEnergyExpenditureQuery(userId);

                    var response = await mediator.Send(query, cancellationToken);

                    return Results.Json(
                        response,
                        statusCode: response.StatusCode);
                })
                .RequireAuthorization()
                .WithName("GetEnergyExpenditure")
                .WithTags("Fitness Assessment");

            // Nutrition forwards the authenticated user token; reuse the assessment query.
            app.MapGet("/api/fitness-profile/me/tdee", async (
                ClaimsPrincipal user, IMediator mediator, CancellationToken cancellationToken) =>
            {
                if (!Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) || userId == Guid.Empty)
                    return Results.Unauthorized();

                var response = await mediator.Send(new GetEnergyExpenditureQuery(userId), cancellationToken);
                if (!response.Success)
                    return Results.Json(response, statusCode: response.StatusCode);

                var assessment = response.Data;
                if (assessment is null || assessment.Status != EnergyExpenditureStatus.Available ||
                    assessment.TDEE is not decimal tdee || assessment.CalculatedAt is not DateTimeOffset calculatedAt)
                    return Results.Problem(statusCode: StatusCodes.Status422UnprocessableEntity,
                        title: "TDEE unavailable", detail: assessment?.UnavailableReason);

                return Results.Ok(new { tdee, calculatedAt });
            })
            .RequireAuthorization()
            .WithName("GetCurrentTdeeForNutrition")
            .WithTags("Fitness Assessment");
        }
    }
}
