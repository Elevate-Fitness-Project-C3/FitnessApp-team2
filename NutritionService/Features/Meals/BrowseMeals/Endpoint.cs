using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace NutritionService.Features.Meals.BrowseMeals;

public static class Endpoint
{
    public static RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        return app.MapGet(
                "/api/v1/meals",
                HandleAsync)
            .WithName("BrowseMeals")
            .WithTags("Meals")
            .WithSummary("Browse active meals, optionally filtered by name")
            .RequireAuthorization();
    }

    private static async Task<IResult> HandleAsync(
        [FromQuery] string? search,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var query  = new BrowseMealsQuery(search);
        var result = await sender.Send(query, cancellationToken);

        return Results.Ok(result.Value);
    }
}
