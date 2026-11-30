using MediatR;
using Microsoft.AspNetCore.Mvc;
using NutritionService.Common;
using NutritionService.Domain.Enums;

namespace NutritionService.Features.Meals.CreateMeal;

public static class Endpoint
{
    public sealed record CreateMealRequest(
        string Name,
        MealType MealType,
        decimal CaloriesKcal,
        decimal ProteinGrams);

    public static RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        return app.MapPost(
                "/api/v1/meals",
                HandleAsync)
            .WithName("CreateMeal")
            .WithTags("Meals")
            .WithSummary("Create a new meal in the catalog (Admin only)")
        .RequireAuthorization(policy => policy.RequireRole(RoleNames.Admin));
    }

    private static async Task<IResult> HandleAsync(
        [FromBody] CreateMealRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new CreateMealCommand(
            request.Name,
            request.MealType,
            request.CaloriesKcal,
            request.ProteinGrams);

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            return Results.Problem(
                title: result.Error.Code,
                detail: result.Error.Description,
                statusCode: StatusCodes.Status400BadRequest);
        }

        return Results.Created($"/api/v1/meals/{result.Value}", new { id = result.Value });
    }
}
