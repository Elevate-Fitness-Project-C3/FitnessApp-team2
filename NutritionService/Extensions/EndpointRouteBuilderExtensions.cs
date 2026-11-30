namespace NutritionService.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapNutritionEndpoints(
        this IEndpointRouteBuilder app)
    {
        // Nutrition Goals
        NutritionService.Features.NutritionGoals.SetNutritionGoal.Endpoint
            .MapEndpoint(app);

        // Meal Catalog – Admin mutations
        NutritionService.Features.Meals.CreateMeal.Endpoint
            .MapEndpoint(app);

        NutritionService.Features.Meals.UpdateMeal.Endpoint
            .MapEndpoint(app);

        NutritionService.Features.Meals.DeactivateMeal.Endpoint
            .MapEndpoint(app);

        // Meal Catalog – User browsing
        NutritionService.Features.Meals.BrowseMeals.Endpoint
            .MapEndpoint(app);

        NutritionService.Features.Meals.GetMealDetails.Endpoint
            .MapEndpoint(app);

        return app;
    }
}