namespace TrainingService.Features.TrainingPrograms.Recommendations.DTOs;

public sealed record ProgramCompatibilityResult(
    bool IsCompatible,
    bool GoalMatches,
    int LevelPenalty,
    int DaysPenalty,
    IReadOnlyList<string> Concerns);