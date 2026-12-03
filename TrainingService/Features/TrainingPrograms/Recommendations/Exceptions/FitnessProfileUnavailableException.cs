namespace TrainingService.Features.TrainingPrograms.Recommendations.Exceptions;

public sealed class FitnessProfileUnavailableException : Exception
{
    public FitnessProfileUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
