namespace TrainingService.Features.TrainingPrograms.Selection.DTOs;

public sealed record SelectProgramRequest(bool ConfirmWarnings = false);

public sealed record ProgramSelectionPreviewDto
{
    public int ProgramId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Goal { get; init; } = string.Empty;
    public string Level { get; init; } = string.Empty;
    public int DurationWeeks { get; init; }
    public int DaysPerWeek { get; init; }
    public string AccessTier { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public bool IsCompatible { get; init; }
    public bool RequiresWarningConfirmation { get; init; }
    public List<string> CompatibilityWarnings { get; init; } = [];
    public bool IsEligible { get; init; }
    public string? BlockingReason { get; init; }
}

public sealed record ProgramSelectionResultDto
{
    public int AttemptId { get; init; }
    public int ProgramId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public bool WarningsConfirmed { get; init; }
    public List<string> AppliedWarnings { get; init; } = [];
    public DateTime StartedAtUtc { get; init; }
    public string Message { get; init; } = string.Empty;
}
