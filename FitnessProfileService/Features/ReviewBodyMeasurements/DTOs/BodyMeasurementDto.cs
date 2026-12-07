namespace FitnessProfileService.Features.ReviewBodyMeasurements.DTOs
{
    public record BodyMeasurementDto
    (
        string MeasurementId,
    decimal HeightCm,
    decimal WeightKg,
    DateTimeOffset RecordedAt
);
}
