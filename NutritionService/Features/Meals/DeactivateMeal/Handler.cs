using MediatR;
using NutritionService.Common;
using NutritionService.Common.Abstractions;
using NutritionService.Domain.Errors;
using NutritionService.Domain.Repositories;

namespace NutritionService.Features.Meals.DeactivateMeal;

public sealed class DeactivateMealHandler : IRequestHandler<DeactivateMealCommand, Result>
{
    private readonly IMealRepository _mealRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateMealHandler(IMealRepository mealRepository, IUnitOfWork unitOfWork)
    {
        _mealRepository = mealRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeactivateMealCommand command,
        CancellationToken cancellationToken)
    {
        var meal = await _mealRepository.GetByIdAsync(command.MealId, cancellationToken);

        if (meal is null)
            return Result.Failure(MealErrors.NotFound);

        if (!meal.IsActive)
            return Result.Failure(MealErrors.AlreadyInactive);

        meal.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
