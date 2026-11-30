using MediatR;
using NutritionService.Common;
using NutritionService.Domain.Errors;

namespace NutritionService.Features.Meals.DeactivateMeal;

public static class Endpoint
{
    public static RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        return app.MapDelete(
                "/api/v1/meals/{id:guid}/deactivate",
                HandleAsync)
            .WithName("DeactivateMeal")
            .WithTags("Meals")
            .WithSummary("Deactivate a meal from the catalog (Admin only)")
            .RequireAuthorization(policy => policy.RequireRole(RoleNames.Admin));
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateMealCommand(id);

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error == MealErrors.NotFound)
            {
                return Results.Problem(
                    title: result.Error.Code,
                    detail: result.Error.Description,
                    statusCode: StatusCodes.Status404NotFound);
            }

            return Results.Problem(
                title: result.Error.Code,
                detail: result.Error.Description,
                statusCode: StatusCodes.Status400BadRequest);
        }

        return Results.NoContent();
    }
}
