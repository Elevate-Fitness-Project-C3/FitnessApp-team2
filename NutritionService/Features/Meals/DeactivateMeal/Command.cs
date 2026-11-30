using MediatR;
using NutritionService.Common;

namespace NutritionService.Features.Meals.DeactivateMeal;

public sealed record DeactivateMealCommand(Guid MealId) : IRequest<Result>;
