namespace TrainingService.Features.TrainingPrograms.Selection.Exceptions;

public sealed class WarningConfirmationRequiredException : Exception
{
    public IReadOnlyList<string> Warnings { get; }

    public WarningConfirmationRequiredException(IReadOnlyList<string> warnings)
        : base("This program has compatibility warnings that require explicit confirmation before selection.")
    {
        Warnings = warnings;
    }
}
