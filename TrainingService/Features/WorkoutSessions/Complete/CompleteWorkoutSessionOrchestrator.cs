using Gym.Contracts;
using MassTransit;
using MediatR;
using TrainingService.Features.GetProgramWorkouts.Get;
using TrainingService.Features.WorkoutSessions.Commands;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Queries;
using TrainingService.Repositories.Interfaces;
using TrainingService.Validation;

namespace TrainingService.Features.WorkoutSessions.Complete;

public sealed class CompleteWorkoutSessionOrchestrator
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;

    public CompleteWorkoutSessionOrchestrator(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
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

        // only an in progress session can be completed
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

        // at least one exercise has to be performed
        var performedCount = await _mediator.Send(
            new CountPerformedSessionExercisesQuery(sessionId),
            cancellationToken);

        if (performedCount == 0)
        {
            throw new InvalidOperationException(
                "At least one performed exercise is required before a workout session can be completed.");
        }

        var programWorkout = await _mediator.Send(
            new GetProgramWorkoutByIdQuery(session.ProgramWorkoutId),
            cancellationToken);

        if (programWorkout is null)
        {
            throw new KeyNotFoundException(
                $"Scheduled workout with ID '{session.ProgramWorkoutId}' was not found.");
        }

        // 2. Atomically complete session, check full program slot completion,
        //    and stage WorkoutCompleted event in the MassTransit EF Core Outbox.
        var completionId = Guid.NewGuid();
        var completedAtUtc = DateTime.UtcNow;

        await _unitOfWork.ExecuteAsync(async () =>
        {
            var result = await _mediator.Send(
                new CompleteWorkoutSessionCommand(sessionId, completionId, completedAtUtc),
                cancellationToken);

            if (!result.IsSuccess)
            {
                throw new InvalidOperationException(
                    result.ErrorMessage ?? "The workout session could not be completed.");
            }

            // Check unique slot completion across the user's program attempt
            var scheduledSlots = await _mediator.Send(
                new GetProgramWorkoutsQuery(programWorkout.ProgramId),
                cancellationToken);

            var completedSlotIds = (await _mediator.Send(
                new GetCompletedProgramWorkoutIdsQuery(session.UserProgramId),
                cancellationToken)).ToHashSet();

            if (scheduledSlots.Count > 0 &&
                scheduledSlots.All(slot => completedSlotIds.Contains(slot.ProgramWorkoutId)))
            {
                var programResult = await _mediator.Send(
                    new CompleteUserTrainingProgramCommand(session.UserProgramId, completedAtUtc),
                    cancellationToken);

                if (!programResult.IsSuccess)
                {
                    throw new InvalidOperationException(
                        programResult.ErrorMessage ?? "The training program attempt could not be marked completed.");
                }
            }

            await _publishEndpoint.Publish(
                new WorkoutCompleted(
                    CompletionId: completionId,
                    SessionId: sessionId,
                    UserId: userId,
                    ProgramId: programWorkout.ProgramId,
                    ProgramWorkoutId: session.ProgramWorkoutId,
                    CompletedAtUtc: completedAtUtc,
                    Version: 1),
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        });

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
