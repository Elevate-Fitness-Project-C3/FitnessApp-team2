using FluentValidation;

namespace NutritionService.Features.Meals.UpdateMeal;

public sealed class UpdateMealValidator : AbstractValidator<UpdateMealCommand>
{
    public UpdateMealValidator()
    {
        RuleFor(x => x.MealId)
            .NotEmpty()
            .WithMessage("Meal ID is required.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Meal name is required.")
            .MaximumLength(200)
            .WithMessage("Meal name must not exceed 200 characters.");

        RuleFor(x => x.MealType)
            .Must(mt => Enum.IsDefined(mt))
            .WithMessage("Meal type is invalid.");

        RuleFor(x => x.CaloriesKcal)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Calories must not be negative.");

        RuleFor(x => x.ProteinGrams)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Protein grams must not be negative.");
    }
}
