using FitnessProfileService.Features.FitnessAssessment.Common.Enums;

namespace FitnessProfileService.Features.FitnessAssessment.Common.Services
{
    public interface IFitnessAssessmentCalculator
    {
        BMICategory GetBMICategory(decimal bmi);

    }
}
