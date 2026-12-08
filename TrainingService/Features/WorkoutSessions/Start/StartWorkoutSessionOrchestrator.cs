using MediatR;
using TrainingService.Features.TrainingPrograms.Selection.Services;
using TrainingService.Repositories.Interfaces;
using TrainingService.Features.WorkoutSessions.Commands;
using TrainingService.Features.WorkoutSessions.Queries;

namespace TrainingService.Features.WorkoutSessions.Start;

public record StartWorkoutSessionOutcome(
    WorkoutSessionDetailsDto Session,
    bool AlreadyExisted);

public sealed class StartWorkoutSessionOrchestrator
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProgramLifecycleLock _lifecycleLock;

    public StartWorkoutSessionOrchestrator(
        IMediator mediator, IUnitOfWork unitOfWork, IProgramLifecycleLock lifecycleLock)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _lifecycleLock = lifecycleLock;
    }

    public Task<StartWorkoutSessionOutcome> Execute(
        Guid userId,
        int programWorkoutId,
        CancellationToken cancellationToken)
    {
        // Share the transaction-owned per-user lock with activation and stop.
        // Re-read the active attempt, slot and open session only after acquisition.
        return _unitOfWork.ExecuteAsync(async () =>
        {
            await _lifecycleLock.AcquireAsync(userId, cancellationToken);
            return await ExecuteUnderLockAsync(userId, programWorkoutId, cancellationToken);
        });
    }

    private async Task<StartWorkoutSessionOutcome> ExecuteUnderLockAsync(
        Guid userId, int programWorkoutId, CancellationToken cancellationToken)
    {
        // 1. The user must have an active program attempt
        var activeProgram = await _mediator.Send(
            new GetActiveUserTrainingProgramQuery(userId),
            cancellationToken);

        if (activeProgram is null)
        {
            throw new KeyNotFoundException(
                "You do not have an active training program. Select a training program before starting a workout.");
        }

        // 2. The requested slot must belong to the active program
        var programWorkout = await _mediator.Send(
            new GetProgramWorkoutByIdQuery(programWorkoutId),
            cancellationToken);

        if (programWorkout is null)
        {
            throw new KeyNotFoundException(
                $"Scheduled workout with ID '{programWorkoutId}' was not found.");
        }

        if (programWorkout.ProgramId != activeProgram.ProgramId)
        {
            throw new KeyNotFoundException(
                $"Scheduled workout with ID '{programWorkoutId}' does not belong to your active training program.");
        }

        // 3. A user may only have one InProgress session (AC 01).
        //    Re-opening the same slot returns the existing session instead of a duplicate (AC 02).
        var openSession = await _mediator.Send(
            new GetInProgressWorkoutSessionQuery(userId),
            cancellationToken);

        if (openSession is not null)
        {
            if (openSession.UserProgramId == activeProgram.Id &&
                openSession.ProgramWorkoutId == programWorkoutId)
            {
                var existingDetails = await _mediator.Send(
                    new GetWorkoutSessionDetailsQuery(userId, openSession.Id),
                    cancellationToken);

                if (existingDetails is not null)
                {
                    return new StartWorkoutSessionOutcome(existingDetails, AlreadyExisted: true);
                }
            }

            throw new InvalidOperationException(
                "You already have a workout session in progress. Finish or cancel it before starting another one.");
        }

        // 4. Open the session
        var sessionId = await _mediator.Send(
            new StartWorkoutSessionCommand(
                userId,
                activeProgram.Id,
                programWorkoutId),
            cancellationToken);

        var details = await _mediator.Send(
            new GetWorkoutSessionDetailsQuery(userId, sessionId),
            cancellationToken);

        if (details is null)
        {
            throw new InvalidOperationException("The workout session could not be loaded after it was created.");
        }

        return new StartWorkoutSessionOutcome(details, AlreadyExisted: false);
    }
}
