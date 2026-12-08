using FitnessProfileService.Common.Extensions;
using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Features.ReviewBodyMeasurements.DTOs;
using FitnessProfileService.Features.ReviewBodyMeasurements.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.ReviewBodyMeasurements.Handlers
{
    public class GetBodyMeasurementsQueryHandler
    : IRequestHandler<GetBodyMeasurementsQuery,
        RequestResponse<PaginatedResult<BodyMeasurementDto>>>
    {
        private readonly IGenericRepository<BodyMeasurement> _repository;

        public GetBodyMeasurementsQueryHandler(
            IGenericRepository<BodyMeasurement> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<PaginatedResult<BodyMeasurementDto>>> Handle(
            GetBodyMeasurementsQuery request,
            CancellationToken cancellationToken)
        {
            // Retrieve measurements belonging to the requested user
            // ordered from newest to oldest.

            var result = await _repository.GetAll()
                .AsNoTracking()
        .Where(x => x.UserId == request.UserId)
        .OrderByDescending(x => x.RecordedAt)
        .ThenByDescending(x => x.MeasurementId)
        .Select(x => new BodyMeasurementDto(
            x.MeasurementId.ToString(),
            x.HeightCm,
            x.WeightKg,
            x.RecordedAt
        ))
        .ToPaginatedResultAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken
        );

            return RequestResponse<PaginatedResult<BodyMeasurementDto>>.Ok(
                result
                );
        }
    }
}
