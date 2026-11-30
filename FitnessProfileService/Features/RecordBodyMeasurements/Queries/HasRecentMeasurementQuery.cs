using FitnessProfileService.Common.Responses;
using MediatR;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Queries
{
    public record HasRecentMeasurementQuery(Guid UserId)
    : IRequest<RequestResponse<bool>>;
}
