using FitnessProfileService.Common.Responses;
using FitnessProfileService.Features.ReviewBodyMeasurements.DTOs;
using MediatR;

namespace FitnessProfileService.Features.ReviewBodyMeasurements.Queries
{
    public record GetBodyMeasurementsQuery
   (Guid UserId,
     int  PageNumber = 1,
    int PageSize = 10
) : IRequest<RequestResponse<PaginatedResult<BodyMeasurementDto>>>;
}
