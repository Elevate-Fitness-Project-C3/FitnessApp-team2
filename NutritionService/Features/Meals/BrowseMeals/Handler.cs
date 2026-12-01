using MediatR;
using NutritionService.Common;
using NutritionService.Domain.Repositories;

namespace NutritionService.Features.Meals.BrowseMeals;

public sealed class BrowseMealsHandler
    : IRequestHandler<BrowseMealsQuery, Result<IReadOnlyList<BrowseMealsResponse>>>
{
    private readonly IMealRepository _mealRepository;

    public BrowseMealsHandler(IMealRepository mealRepository)
    {
        _mealRepository = mealRepository;
    }

    public async Task<Result<IReadOnlyList<BrowseMealsResponse>>> Handle(
        BrowseMealsQuery query,
        CancellationToken cancellationToken)
    {
        var meals = await _mealRepository.GetActiveMealsAsync(query.Search, cancellationToken);

        var responses = meals
            .Select(m => new BrowseMealsResponse(
                m.Id,
                m.Name,
                m.MealType,
                m.CaloriesKcal,
                m.ProteinGrams))
            .ToList();

        return Result.Success<IReadOnlyList<BrowseMealsResponse>>(responses);
    }
}
