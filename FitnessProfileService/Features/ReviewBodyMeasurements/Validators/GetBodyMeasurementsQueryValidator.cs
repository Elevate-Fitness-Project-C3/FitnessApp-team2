using FitnessProfileService.Features.ReviewBodyMeasurements.Queries;
using FluentValidation;

namespace FitnessProfileService.Features.ReviewBodyMeasurements.Validators
{
    public class GetBodyMeasurementsQueryValidator
            : AbstractValidator<GetBodyMeasurementsQuery>
    {
        public GetBodyMeasurementsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than zero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50)
                .WithMessage("Page size must be between 1 and 50.");
        }
    }
}