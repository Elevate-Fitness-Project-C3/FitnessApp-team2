using NutritionService.Common;

namespace NutritionService.Domain.Errors;

public static class MealErrors
{
    public static readonly Error NotFound = new(
        "Meal.NotFound",
        "No meal was found with the specified identifier.");

    public static readonly Error AlreadyInactive = new(
        "Meal.AlreadyInactive",
        "The meal is already deactivated.");

    public static readonly Error CannotUpdateInactive = new(
        "Meal.CannotUpdateInactive",
        "Cannot update a deactivated meal.");
}
