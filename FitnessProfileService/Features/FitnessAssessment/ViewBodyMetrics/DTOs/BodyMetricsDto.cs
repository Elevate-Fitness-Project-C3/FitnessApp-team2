using FitnessProfileService.Features.FitnessAssessment.Common.Enums;

namespace FitnessProfileService.Features.FitnessAssessment.ViewBodyMetrics.DTOs
{
    public class BodyMetricsDto
    {
        public decimal? BMI { get; set; }

        public string? BMICategory { get; set; }

        public decimal? WeightChangeKg { get; set; }

        public string WeightUnit { get; set; } = "kg";

        public string BMIUnit { get; set; } = "kg/m²";
    }
}
