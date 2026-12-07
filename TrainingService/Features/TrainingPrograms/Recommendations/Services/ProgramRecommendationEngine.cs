using TrainingService.Features.TrainingPrograms.Recommendations.DTOs;
using TrainingService.Features.TrainingPrograms.Recommendations.Queries;

namespace TrainingService.Features.TrainingPrograms.Recommendations.Services;

public static class ProgramRecommendationEngine
{
    public static UserRecommendationCriteriaDto ValidateOnboarding(UserFitnessPreferencesDto? preferences)
        => ProgramCompatibilityEvaluator.ValidateOnboarding(preferences);

    public static ProgramCompatibilityResult EvaluateCompatibility(
        string? programGoal,
        string? programLevel,
        int programDaysPerWeek,
        UserFitnessPreferencesDto? preferences)
        => ProgramCompatibilityEvaluator.Evaluate(programGoal, programLevel, programDaysPerWeek, preferences);

    public static ProgramRecommendationsResponseDto Rank(
        UserFitnessPreferencesDto? preferences,
        IReadOnlyCollection<PublishedProgramCandidateDto> publishedPrograms,
        bool hasPremiumAccess)
        => ProgramRecommendationRanker.Rank(preferences, publishedPrograms, hasPremiumAccess);
}