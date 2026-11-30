using MediatR;
using NutritionService.Common;

namespace NutritionService.Features.Meals.GetMealDetails;

public sealed record GetMealDetailsQuery(Guid MealId)
    : IRequest<Result<GetMealDetailsResponse>>;
