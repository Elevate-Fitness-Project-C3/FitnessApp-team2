using MediatR;
using NutritionService.Common;
using NutritionService.Common.Abstractions;
using NutritionService.Domain.Entities;
using NutritionService.Domain.Repositories;

namespace NutritionService.Features.Meals.CreateMeal;

public sealed class CreateMealHandler : IRequestHandler<CreateMealCommand, Result<Guid>>
{
    private readonly IMealRepository _mealRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateMealHandler(IMealRepository mealRepository, IUnitOfWork unitOfWork)
    {
        _mealRepository = mealRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateMealCommand command,
        CancellationToken cancellationToken)
    {
        var meal = Meal.Create(
            command.Name,
            command.MealType,
            command.CaloriesKcal,
            command.ProteinGrams);

        _mealRepository.Add(meal);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(meal.Id);
    }
}
