using FitnessProfileService.Features.FitnessAssessment.Common.Enums;

namespace FitnessProfileService.Features.FitnessAssessment.Common.Services
{
    public class FitnessAssessmentCalculator : IFitnessAssessmentCalculator
    {
        public BMICategory GetBMICategory(decimal bmi)
        {
            return bmi switch
            {
                < 18.5m => BMICategory.Underweight,
                < 25m => BMICategory.Normal,
                < 30m => BMICategory.Overweight,
                _ => BMICategory.Obese
            };
        }
    }
}
