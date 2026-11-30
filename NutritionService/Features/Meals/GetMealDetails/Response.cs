using NutritionService.Domain.Enums;

namespace NutritionService.Features.Meals.GetMealDetails;

public sealed record GetMealDetailsResponse(
    Guid Id,
    string Name,
    MealType MealType,
    decimal CaloriesKcal,
    decimal ProteinGrams,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
