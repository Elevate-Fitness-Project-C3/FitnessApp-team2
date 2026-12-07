using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Domain.Extensions;
using FitnessProfileService.Features.FitnessAssessment.Common.Enums;

namespace FitnessProfileService.Features.FitnessAssessment.Common.Services
{
    public class FitnessAssessmentCalculator : IFitnessAssessmentCalculator
    {
        public int? CalculateAge(DateOnly dateOfBirth)
        {

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (dateOfBirth > today)
                return null;

            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age))
                age--;

            return age;
        }

        public decimal? CalculateBMR(decimal weightKg, decimal heightCm, int age, Gender gender)
        {
            decimal? genderAdjustment = gender switch
            {
                Gender.Male => 5m,
                Gender.Female => -161m,
                _ => null
            };
            if (genderAdjustment == null)
            {
                return null;
            }
            return (10m * weightKg) + (6.25m * heightCm) - (5m * age) + genderAdjustment.Value;
        }

        public decimal? CalculateTDEE(decimal? bmr, PhysicalActivityLevel activityLevel)
        {
            if(bmr==null|| bmr <= 0)
            {
                return null;
            }

            var activityFactor = activityLevel.GetActivityFactor();

           
            return bmr * activityFactor;

            
        }

     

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
