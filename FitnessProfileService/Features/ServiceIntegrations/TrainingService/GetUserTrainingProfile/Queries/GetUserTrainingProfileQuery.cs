using FitnessProfileService.Common.Responses;
using FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.DTOs;
using MediatR;

namespace FitnessProfileService.Features.ServiceIntegrations.TrainingService.GetUserTrainingProfile.Queries
{
    public record GetUserTrainingProfileQuery(Guid userId)
        : IRequest<RequestResponse<UserTrainingProfileDto>>;
}
