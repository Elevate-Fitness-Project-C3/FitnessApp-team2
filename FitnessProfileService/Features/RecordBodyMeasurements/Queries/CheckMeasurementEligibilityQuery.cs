using FitnessProfileService.Common.Responses;
using FitnessProfileService.Features.RecordBodyMeasurements.DTOs;
using FitnessProfileService.Features.RecordBodyMeasurements.Enums;
using MediatR;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Queries
{
    public record CheckMeasurementEligibilityQuery(Guid UserId)
    : IRequest<RequestResponse<MeasurementEligibilityDto>>;
}
