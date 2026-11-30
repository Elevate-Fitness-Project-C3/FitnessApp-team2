namespace FitnessProfileService.Features.ReviewBodyMeasurements.DTOs
{
    public record BodyMeasurementDto
    (
    decimal HeightCm,
    decimal WeightKg,
    DateTimeOffset RecordedAt
);
}
