using MediatR;
using TrainingService.Features.WorkoutSessions.Commands;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Queries;
using TrainingService.Validation;

namespace TrainingService.Features.WorkoutSessions.Complete;

public sealed class CompleteWorkoutSessionOrchestrator
{
    private readonly IMediator _mediator;

    public CompleteWorkoutSessionOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<WorkoutSessionDetailsDto> Execute(
        Guid userId,
        int sessionId,
        bool confirmFinish,
        CancellationToken cancellationToken)
    {
        // 1. The session must exist and belong to the caller
        var session = await _mediator.Send(
            new GetWorkoutSessionByIdQuery(sessionId),
            cancellationToken);

        if (session is null)
        {
            throw new KeyNotFoundException($"Workout session '{sessionId}' was not found.");
        }

        if (session.UserId != userId)
        {
            throw new UnauthorizedAccessException("This workout session belongs to another user.");
        }

        // AC 06: only an in progress session can be completed
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            throw new InvalidOperationException(
                $"Workout session '{sessionId}' is already {session.Status} and cannot be completed again.");
        }

        // AC 05: the user has to confirm the finish explicitly
        if (!confirmFinish)
        {
            throw new RequestValidationException(new Dictionary<string, string[]>
            {
                { "ConfirmFinish", ["ConfirmFinish must be true to complete a workout session."] }
            });
        }

        // AC 05: at least one exercise has to be performed
        var performedCount = await _mediator.Send(
            new CountPerformedSessionExercisesQuery(sessionId),
            cancellationToken);

        if (performedCount == 0)
        {
            throw new InvalidOperationException(
                "At least one performed exercise is required before a workout session can be completed.");
        }

        // AC 04: the session becomes a completed workout
        var result = await _mediator.Send(
            new CompleteWorkoutSessionCommand(sessionId),
            cancellationToken);

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(result.ErrorMessage ?? "The workout session could not be completed.");
        }

        var details = await _mediator.Send(
            new GetWorkoutSessionDetailsQuery(userId, sessionId),
            cancellationToken);

        if (details is null)
        {
            throw new InvalidOperationException("The workout session could not be loaded after it was completed.");
        }

        return details;
    }
}
