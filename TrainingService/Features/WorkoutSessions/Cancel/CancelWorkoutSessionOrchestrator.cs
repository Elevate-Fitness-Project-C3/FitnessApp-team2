using MediatR;
using TrainingService.Features.WorkoutSessions.Commands;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Queries;

namespace TrainingService.Features.WorkoutSessions.Cancel;

public sealed class CancelWorkoutSessionOrchestrator
{
    private readonly IMediator _mediator;

    public CancelWorkoutSessionOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<WorkoutSessionDetailsDto> Execute(
        Guid userId,
        int sessionId,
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

        // AC 06: only an in progress session can be canceled
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            throw new InvalidOperationException(
                $"Workout session '{sessionId}' is already {session.Status} and cannot be canceled.");
        }

        // AC 04: a canceled session never counts as a completed workout
        var result = await _mediator.Send(
            new CancelWorkoutSessionCommand(sessionId),
            cancellationToken);

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(result.ErrorMessage ?? "The workout session could not be canceled.");
        }

        var details = await _mediator.Send(
            new GetWorkoutSessionDetailsQuery(userId, sessionId),
            cancellationToken);

        if (details is null)
        {
            throw new InvalidOperationException("The workout session could not be loaded after it was canceled.");
        }

        return details;
    }
}
