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

            if (dateOfBirth == DateOnly.MinValue || dateOfBirth > today)
                return null;

            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age))
                age--;

            return age;
        }

        public decimal? CalculateBMR(decimal weightKg, decimal heightCm, int age, Gender gender)
        {
            // Mifflin-St Jeor adult estimate; measurement ranges match onboarding validation.
            if (weightKg < 20m || weightKg > 300m || heightCm < 50m || heightCm > 250m || age < 18)
                return null;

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
            var estimate = (10m * weightKg) + (6.25m * heightCm) - (5m * age) + genderAdjustment.Value;
            return estimate > 0m ? estimate : null;
        }

        public decimal? CalculateTDEE(decimal? bmr, PhysicalActivityLevel activityLevel)
        {
            if (bmr is null || bmr <= 0 || !Enum.IsDefined(activityLevel))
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
