using TrainingService.Features.TrainingPrograms.Recommendations.DTOs;
using TrainingService.Features.TrainingPrograms.Recommendations.Enums;
using TrainingService.Features.TrainingPrograms.Recommendations.Queries;
using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.TrainingPrograms.Recommendations.Services;

public static class ProgramRecommendationRanker
{
    public static ProgramRecommendationsResponseDto Rank(
        UserFitnessPreferencesDto? preferences,
        IReadOnlyCollection<PublishedProgramCandidateDto> publishedPrograms,
        bool hasPremiumAccess)
    {
        var criteria = ProgramCompatibilityEvaluator.ValidateOnboarding(preferences);
        var userGoal = preferences!.PrimaryFitnessGoal!.Value;
        var userLevel = preferences.TrainingExperienceLevel!.Value;
        var userDays = preferences.AvailableDaysPerWeek!.Value;

        var evaluated = publishedPrograms
            .Select(program => EvaluateProgram(program, userGoal, userLevel, userDays, hasPremiumAccess))
            .OrderByDescending(x => x.Dto.IsCompatible)
            .ThenBy(x => x.Dto.CompatibilityConcerns.Count)
            .ThenByDescending(x => x.GoalMatches)
            .ThenBy(x => x.LevelPenalty)
            .ThenBy(x => x.DaysPenalty)
            .ThenBy(x => x.Dto.IsLocked)
            .ThenBy(x => x.Dto.Id)
            .Select(x => x.Dto)
            .ToList();

        return new ProgramRecommendationsResponseDto(criteria, evaluated);
    }

    private static EvaluatedProgram EvaluateProgram(
        PublishedProgramCandidateDto program,
        ProfileFitnessGoal userGoal,
        ProfileExperienceLevel userLevel,
        int userDays,
        bool hasPremiumAccess)
    {
        var compatibility = ProgramCompatibilityEvaluator.EvaluateCore(
            program.Goal,
            program.Level,
            program.DaysPerWeek,
            userGoal,
            userLevel,
            userDays);

        var isLocked = program.AccessTier == AccessTier.Premium && !hasPremiumAccess;

        var dto = new RecommendedProgramDto
        {
            Id = program.Id,
            Title = program.Title,
            Goal = program.Goal,
            Level = program.Level,
            DurationWeeks = program.DurationWeeks,
            DaysPerWeek = program.DaysPerWeek,
            AccessTier = program.AccessTier.ToString(),
            IsLocked = isLocked,
            Description = program.Description,
            IsCompatible = compatibility.IsCompatible,
            MatchStatus = compatibility.IsCompatible ? "Compatible" : "Alternative",
            CompatibilityConcerns = compatibility.Concerns.ToList()
        };

        return new EvaluatedProgram(
            dto,
            compatibility.GoalMatches,
            compatibility.LevelPenalty,
            compatibility.DaysPenalty);
    }

    private sealed record EvaluatedProgram(
        RecommendedProgramDto Dto,
        bool GoalMatches,
        int LevelPenalty,
        int DaysPenalty);
}