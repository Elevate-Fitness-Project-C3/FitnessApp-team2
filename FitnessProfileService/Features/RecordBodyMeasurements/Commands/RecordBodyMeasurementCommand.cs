using FitnessProfileService.Common.Responses;
using MediatR;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Commands
{
    public record RecordBodyMeasurementCommand(
        Guid UserId,
        decimal HeightCm,
        decimal WeightKg
    ) : IRequest<RequestResponse<bool>>;
}
