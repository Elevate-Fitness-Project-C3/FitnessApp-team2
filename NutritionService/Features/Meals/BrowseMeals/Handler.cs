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
        var responses = await _mealRepository.GetActiveMealsAsync(
            query.Search,
            m => new BrowseMealsResponse(
                m.Id,
                m.Name,
                m.MealType,
                m.CaloriesKcal,
                m.ProteinGrams),
            cancellationToken);

        return Result.Success(responses);
    }
}
