using FitnessProfileService.Features.RecordBodyMeasurements.Commands;
using FluentValidation;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Validators
{
    public class RecordBodyMeasurementValidator
     : AbstractValidator<RecordBodyMeasurementCommand>
    {
        public RecordBodyMeasurementValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User ID is required.");

            RuleFor(x => x.HeightCm)
              .InclusiveBetween(50, 250)
              .WithMessage("Height must be between 50 and 250 cm.");

            RuleFor(x => x.WeightKg)
                .InclusiveBetween(20, 300)
                .WithMessage("Weight must be between 20 and 300 kg.");
        }

    }
}
