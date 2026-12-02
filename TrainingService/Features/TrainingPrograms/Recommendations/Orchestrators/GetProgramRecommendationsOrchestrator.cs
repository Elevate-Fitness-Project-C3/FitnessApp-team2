using MediatR;
using TrainingService.Features.TrainingPrograms.Recommendations.DTOs;
using TrainingService.Features.TrainingPrograms.Recommendations.Queries;
using TrainingService.Features.TrainingPrograms.Recommendations.Services;

namespace TrainingService.Features.TrainingPrograms.Recommendations.Orchestrators;

public sealed class GetProgramRecommendationsOrchestrator
{
    private readonly IFitnessProfileClient _fitnessProfileClient;
    private readonly IMediator _mediator;

    public GetProgramRecommendationsOrchestrator(
        IFitnessProfileClient fitnessProfileClient,
        IMediator mediator)
    {
        _fitnessProfileClient = fitnessProfileClient;
        _mediator = mediator;
    }

    public async Task<ProgramRecommendationsResponseDto> Execute(
        bool hasPremiumAccess,
        CancellationToken cancellationToken = default)
    {
        // 1. Read only necessary authorized preferences via Sync HTTP (no RMQ, no cross-DB join)
        var preferences = await _fitnessProfileClient.GetAuthorizedUserPreferencesAsync(cancellationToken);

        // 2. Reject incomplete onboarding before returning any matches
        ProgramRecommendationEngine.ValidateOnboarding(preferences);

        // 3. Query published programs via single-repository projection query
        var publishedPrograms = await _mediator.Send(
            new GetPublishedProgramsForRecommendationQuery(),
            cancellationToken);

        // 4. Rank compatible options first, then meaningful alternatives with compatibility concerns
        return ProgramRecommendationEngine.Rank(preferences, publishedPrograms, hasPremiumAccess);
    }
}
