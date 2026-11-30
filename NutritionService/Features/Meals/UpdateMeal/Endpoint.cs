using MediatR;
using Microsoft.AspNetCore.Mvc;
using NutritionService.Common;
using NutritionService.Domain.Enums;
using NutritionService.Domain.Errors;

namespace NutritionService.Features.Meals.UpdateMeal;

public static class Endpoint
{
    public sealed record UpdateMealRequest(
        string Name,
        MealType MealType,
        decimal CaloriesKcal,
        decimal ProteinGrams);

    public static RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        return app.MapPut(
                "/api/v1/meals/{id:guid}",
                HandleAsync)
            .WithName("UpdateMeal")
            .WithTags("Meals")
            .WithSummary("Update an existing meal (Admin only)")
        .RequireAuthorization(policy => policy.RequireRole(RoleNames.Admin));
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        [FromBody] UpdateMealRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMealCommand(
            id,
            request.Name,
            request.MealType,
            request.CaloriesKcal,
            request.ProteinGrams);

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
