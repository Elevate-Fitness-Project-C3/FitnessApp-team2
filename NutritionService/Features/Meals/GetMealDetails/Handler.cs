using MediatR;
using NutritionService.Common;
using NutritionService.Domain.Errors;
using NutritionService.Domain.Repositories;

namespace NutritionService.Features.Meals.GetMealDetails;

public sealed class GetMealDetailsHandler
    : IRequestHandler<GetMealDetailsQuery, Result<GetMealDetailsResponse>>
{
    private readonly IMealRepository _mealRepository;

    public GetMealDetailsHandler(IMealRepository mealRepository)
    {
        _mealRepository = mealRepository;
    }

    public async Task<Result<GetMealDetailsResponse>> Handle(
        GetMealDetailsQuery query,
        CancellationToken cancellationToken)
    {
        var meal = await _mealRepository.GetActiveByIdAsync(query.MealId, cancellationToken);

        if (meal is null)
            return Result.Failure<GetMealDetailsResponse>(MealErrors.NotFound);

        var response = new GetMealDetailsResponse(
            meal.Id,
            meal.Name,
            meal.MealType,
            meal.CaloriesKcal,
            meal.ProteinGrams,
            meal.IsActive,
            meal.CreatedAtUtc,
            meal.UpdatedAtUtc);

        return Result.Success(response);
    }
}
