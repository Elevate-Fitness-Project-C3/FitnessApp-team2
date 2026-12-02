using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Features.RecordBodyMeasurements.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Handlers
{
    public class HasRecentMeasurementQueryHandler
          : IRequestHandler<HasRecentMeasurementQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<BodyMeasurement> _bodyMeasurementRepository;

        public HasRecentMeasurementQueryHandler(
            IGenericRepository<BodyMeasurement> bodyMeasurementRepository)
        {
            _bodyMeasurementRepository = bodyMeasurementRepository;
        }

        public async Task<RequestResponse<bool>> Handle(
            HasRecentMeasurementQuery request,
            CancellationToken cancellationToken)
        {
            var cutoffDate = DateTime.UtcNow.AddHours(-24);

            var hasRecentMeasurement = await _bodyMeasurementRepository.GetAll()
                .AnyAsync(
                x => x.UserId == request.UserId &&
                     x.RecordedAt >= cutoffDate,
                cancellationToken);

            return RequestResponse<bool>.Ok(data: hasRecentMeasurement);
        }

    }
}
