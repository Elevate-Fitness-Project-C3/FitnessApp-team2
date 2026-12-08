namespace TrainingService.Features.TrainingPrograms.Recommendations.Exceptions;

public sealed class IncompleteOnboardingException : Exception
{
    public IReadOnlyList<string> MissingFields { get; }

    public IncompleteOnboardingException(string message, IReadOnlyList<string>? missingFields = null)
        : base(message)
    {
        MissingFields = missingFields ?? [];
    }
}
