using FitnessProfileService.Common.Responses;
using FitnessProfileService.Domain.Contracts;
using FitnessProfileService.Domain.Entities;
using FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.DTOs;
using FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.Handlers
{
    public class GetUserTrainingProfileQueryHandler
        : IRequestHandler<GetUserTrainingProfileQuery, RequestResponse<UserTrainingProfileDto>>
    {
        private readonly IGenericRepository<FitnessProfile> _fitnessProfileRepository;

        public GetUserTrainingProfileQueryHandler(
            IGenericRepository<FitnessProfile> fitnessProfileRepository)
        {
            _fitnessProfileRepository = fitnessProfileRepository;
        }

        public async Task<RequestResponse<UserTrainingProfileDto>> Handle(
            GetUserTrainingProfileQuery request,
            CancellationToken cancellationToken)
        {
            var profile = await _fitnessProfileRepository.GetAll().AsNoTracking()
                .Where(p => p.UserId == request.userId)
                .Select(p => new UserTrainingProfileDto
                {
                    OnboardingStatus = p.OnboardingStatus,
                    PrimaryFitnessGoal = p.PrimaryFitnessGoal,
                    TrainingExperienceLevel = p.TrainingExperienceLevel,
                    AvailableDaysPerWeek = p.AvailableDaysPerWeek
                }).FirstOrDefaultAsync(cancellationToken);
            return profile is not null
                ? RequestResponse<UserTrainingProfileDto>.Ok(profile)
                : RequestResponse<UserTrainingProfileDto>.Fail("User training profile not found.",404);
        }
    }
}
