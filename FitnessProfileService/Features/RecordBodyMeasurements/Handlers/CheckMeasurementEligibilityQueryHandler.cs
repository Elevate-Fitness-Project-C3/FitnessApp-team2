using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Domain.Enums;
using FitnessProfileService.Features.RecordBodyMeasurements.DTOs;
using FitnessProfileService.Features.RecordBodyMeasurements.Enums;
using FitnessProfileService.Features.RecordBodyMeasurements.Queries;
using FitnessProfileService.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.RecordBodyMeasurements.Handlers
{
    public class CheckMeasurementEligibilityQueryHandler
          : IRequestHandler<CheckMeasurementEligibilityQuery, RequestResponse<MeasurementEligibilityDto>>
    {
        private readonly IGenericRepository<FitnessProfile> _fitnessProfilRepo;

        public CheckMeasurementEligibilityQueryHandler(
            IGenericRepository<FitnessProfile> fitnessProfilRepo)
        {
            _fitnessProfilRepo = fitnessProfilRepo;
        }

        public async Task<RequestResponse<MeasurementEligibilityDto>> Handle(
            CheckMeasurementEligibilityQuery request,
            CancellationToken cancellationToken)
        {
            var cutoffDate = DateTimeOffset.UtcNow.AddHours(-24);

            var eligibility = await _fitnessProfilRepo.GetAll() 
                .AsNoTracking()
                .Where(x => x.UserId == request.UserId)
                .Select(x => new
                {
                    x.OnboardingStatus,
                    HasRecentMeasurement = x.BodyMeasurements
                        .Any(m => m.RecordedAt >= cutoffDate)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (eligibility == null ||
                eligibility.OnboardingStatus != OnboardingStatus.Completed)
            {
                return RequestResponse<MeasurementEligibilityDto>.Ok(
                    data: new MeasurementEligibilityDto
                    {
                        Status = MeasurementEligibilityStatus.OnboardingNotCompleted
                    });
            }

            if (eligibility.HasRecentMeasurement)
            {
                return RequestResponse<MeasurementEligibilityDto>.Ok(
                    data: new MeasurementEligibilityDto
                    {
                        Status = MeasurementEligibilityStatus.RecentMeasurementExists
                    });
            }

            return RequestResponse<MeasurementEligibilityDto>.Ok(
                data: new MeasurementEligibilityDto
                {
                    Status = MeasurementEligibilityStatus.Eligible
                });
        }

    }
}
