namespace TrainingService.Features.TrainingPrograms.Recommendations.DTOs;

public enum ProfileOnboardingStatus
{
    NotStarted = 1,
    InProgress = 2,
    Completed = 3
}

public enum ProfileFitnessGoal
{
    LoseWeight = 1,
    BuildMuscle = 2,
    ImproveFitness = 3,
    MaintainWeight = 4
}

public enum ProfileExperienceLevel
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3
}

public sealed record UserFitnessPreferencesDto
{
    public ProfileOnboardingStatus OnboardingStatus { get; init; }
    public ProfileFitnessGoal? PrimaryFitnessGoal { get; init; }
    public ProfileExperienceLevel? TrainingExperienceLevel { get; init; }
    public int? AvailableDaysPerWeek { get; init; }
}

public sealed record UserRecommendationCriteriaDto(
    string PrimaryGoal,
    string ExperienceLevel,
    int AvailableDaysPerWeek
);

public sealed record RecommendedProgramDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Goal { get; init; } = string.Empty;
    public string Level { get; init; } = string.Empty;
    public int DurationWeeks { get; init; }
    public int DaysPerWeek { get; init; }
    public string AccessTier { get; init; } = string.Empty;
    public bool IsLocked { get; init; }
    public string Description { get; init; } = string.Empty;
    public bool IsCompatible { get; init; }
    public string MatchStatus { get; init; } = string.Empty;
    public List<string> CompatibilityConcerns { get; init; } = [];
}

public sealed record ProgramRecommendationsResponseDto(
    UserRecommendationCriteriaDto Criteria,
    List<RecommendedProgramDto> Recommendations
);
