using FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.Enums;

namespace FitnessProfileService.Features.FitnessAssessment.EnergyExpenditure.DTOs
{
    public class EnergyExpenditureDto
    {
        // Estimated kcal/day; Mifflin-St Jeor is scoped to adults.
        public bool IsEstimate => true;
        public string Unit => "kcal/day";
        public string Method => "Mifflin-St Jeor (adults)";
        public DateTimeOffset? CalculatedAt { get; set; }
        public decimal? BMR { get; set; }
        public decimal? TDEE { get; set; }
        public EnergyExpenditureStatus Status { get; set; }
        public string? UnavailableReason { get;  set; }
    }
}
