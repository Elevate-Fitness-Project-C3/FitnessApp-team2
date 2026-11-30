using NutritionService.Domain.Enums;

namespace NutritionService.Features.Meals.BrowseMeals;

public sealed record BrowseMealsResponse(
    Guid Id,
    string Name,
    MealType MealType,
    decimal CaloriesKcal,
    decimal ProteinGrams);
