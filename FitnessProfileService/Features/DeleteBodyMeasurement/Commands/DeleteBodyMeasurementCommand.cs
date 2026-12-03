using FitnessProfileService.Common.Responses;
using MediatR;

namespace FitnessProfileService.Features.DeleteBodyMeasurement.Commands
{
    public record DeleteBodyMeasurementCommand
    (
        Guid UserId,
        Guid MeasurementId
    ) : IRequest<RequestResponse<bool>>;
}
