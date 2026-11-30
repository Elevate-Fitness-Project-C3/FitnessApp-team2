using MediatR;
using NutritionService.Common;
using NutritionService.Domain.Enums;

namespace NutritionService.Features.Meals.CreateMeal;

public sealed record CreateMealCommand(
    string Name,
    MealType MealType,
    decimal CaloriesKcal,
    decimal ProteinGrams
) : IRequest<Result<Guid>>;
