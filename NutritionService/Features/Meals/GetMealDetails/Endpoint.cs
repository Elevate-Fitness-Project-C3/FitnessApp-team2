using MediatR;
using NutritionService.Domain.Errors;

namespace NutritionService.Features.Meals.GetMealDetails;

public static class Endpoint
{
    public static RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder app)
    {
        return app.MapGet(
                "/api/v1/meals/{id:guid}",
                HandleAsync)
            .WithName("GetMealDetails")
            .WithTags("Meals")
            .WithSummary("Get details of an active meal by ID")
        .RequireAuthorization();
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var query  = new GetMealDetailsQuery(id);
        var result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return Results.Problem(
                title: result.Error.Code,
                detail: result.Error.Description,
                statusCode: StatusCodes.Status404NotFound);
        }

        return Results.Ok(result.Value);
    }
}
