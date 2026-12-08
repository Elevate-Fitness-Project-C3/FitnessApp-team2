using TrainingService.Features.TrainingPrograms.Recommendations.DTOs;

namespace TrainingService.Features.TrainingPrograms.Recommendations.Services;

public interface IFitnessProfileClient
{
    Task<UserFitnessPreferencesDto?> GetAuthorizedUserPreferencesAsync(CancellationToken cancellationToken = default);
}
