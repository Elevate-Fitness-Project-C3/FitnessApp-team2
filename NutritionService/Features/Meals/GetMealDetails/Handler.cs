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
        var response = await _mealRepository.GetActiveByIdAsync(
            query.MealId,
            m => new GetMealDetailsResponse(
                m.Id,
                m.Name,
                m.MealType,
                m.CaloriesKcal,
                m.ProteinGrams,
                m.IsActive,
                m.CreatedAtUtc,
                m.UpdatedAtUtc),
            cancellationToken);

        if (response is null)
            return Result.Failure<GetMealDetailsResponse>(MealErrors.NotFound);

        return Result.Success(response);
    }
}
