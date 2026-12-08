using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Features.FitnessAssessment.Common.Enums;

namespace FitnessProfileService.Features.FitnessAssessment.Common.Services
{
    public interface IFitnessAssessmentCalculator
    {
        BMICategory GetBMICategory(decimal bmi);
        decimal? CalculateBMR(decimal weightKg, decimal heightCm,int age,Gender gender);

        decimal? CalculateTDEE(decimal? bmr, PhysicalActivityLevel activityLevel);
        int? CalculateAge(DateOnly dateOfBirth);
    }
}
