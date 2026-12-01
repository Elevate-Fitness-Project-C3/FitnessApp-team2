using MediatR;
using NutritionService.Common;
using NutritionService.Common.Abstractions;
using NutritionService.Domain.Errors;
using NutritionService.Domain.Repositories;

namespace NutritionService.Features.Meals.UpdateMeal;

public sealed class UpdateMealHandler : IRequestHandler<UpdateMealCommand, Result>
{
    private readonly IMealRepository _mealRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMealHandler(IMealRepository mealRepository, IUnitOfWork unitOfWork)
    {
        _mealRepository = mealRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateMealCommand command,
        CancellationToken cancellationToken)
    {
        var meal = await _mealRepository.GetByIdAsync(command.MealId, cancellationToken);

        if (meal is null)
            return Result.Failure(MealErrors.NotFound);

        if (!meal.IsActive)
            return Result.Failure(MealErrors.CannotUpdateInactive);

        meal.Update(
            command.Name,
            command.MealType,
            command.CaloriesKcal,
            command.ProteinGrams);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
