using MediatR;
using NutritionService.Common;

namespace NutritionService.Features.Meals.BrowseMeals;

/// <param name="Search">Optional search term applied to meal name (case-insensitive, partial match).</param>
public sealed record BrowseMealsQuery(string? Search)
    : IRequest<Result<IReadOnlyList<BrowseMealsResponse>>>;
