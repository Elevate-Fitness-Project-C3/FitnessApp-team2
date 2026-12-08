using FitnessProfileService.Domain.Enums;

namespace FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.DTOs
{
    public class UserTrainingProfileDto
    {
        public OnboardingStatus OnboardingStatus { get; set; }

        public FitnessGoal? PrimaryFitnessGoal { get; set; }

        public TrainingExperienceLevel? TrainingExperienceLevel { get; set; }

        public int? AvailableDaysPerWeek { get; set; }
    }
}
