using MediatR;
using NutritionService.Common;
using NutritionService.Domain.Enums;

namespace NutritionService.Features.Meals.UpdateMeal;

public sealed record UpdateMealCommand(
    Guid MealId,
    string Name,
    MealType MealType,
    decimal CaloriesKcal,
    decimal ProteinGrams
) : IRequest<Result>;
