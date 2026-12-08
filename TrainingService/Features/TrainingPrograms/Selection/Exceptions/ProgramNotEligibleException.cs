namespace TrainingService.Features.TrainingPrograms.Selection.Exceptions;

public sealed class ProgramNotEligibleException : Exception
{
    public int StatusCode { get; }
    public string Title { get; }

    public ProgramNotEligibleException(int statusCode, string title, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }
}
