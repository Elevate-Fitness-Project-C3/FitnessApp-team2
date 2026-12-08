using MediatR;
using TrainingService.Features.WorkoutSessions.Commands;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Queries;
using TrainingService.Features.Workouts.Queries;
using TrainingService.Validation;

namespace TrainingService.Features.WorkoutSessions.RecordExercise;

public sealed class RecordSessionExerciseOrchestrator
{
    private readonly IMediator _mediator;

    public RecordSessionExerciseOrchestrator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<SessionExerciseSummaryDto> Execute(
        Guid userId,
        int sessionId,
        int workoutExerciseId,
        SessionExerciseStatus status,
        int? completedSets,
        int? totalReps,
        int? durationSeconds,
        decimal? weightKg,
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

        // AC 06: a finished session can never be edited again
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            throw new InvalidOperationException(
                $"Workout session '{sessionId}' is already {session.Status} and can no longer be modified.");
        }

        // 2. The exercise must be part of the workout scheduled in this session
        var programWorkout = await _mediator.Send(
            new GetProgramWorkoutByIdQuery(session.ProgramWorkoutId),
            cancellationToken);

        if (programWorkout is null)
        {
            throw new KeyNotFoundException(
                $"Scheduled workout with ID '{session.ProgramWorkoutId}' was not found.");
        }

        var workoutExercise = await _mediator.Send(
            new GetWorkoutExerciseByIdQuery(workoutExerciseId),
            cancellationToken);

        if (workoutExercise is null)
        {
            throw new KeyNotFoundException($"Workout exercise '{workoutExerciseId}' was not found.");
        }

        if (workoutExercise.WorkoutId != programWorkout.WorkoutId)
        {
            throw new RequestValidationException(new Dictionary<string, string[]>
            {
                {
                    "WorkoutExerciseId",
                    [$"Workout exercise '{workoutExerciseId}' is not part of the workout scheduled in this session."]
                }
            });
        }

        // 3. The reported performance must match the tracking type of the exercise (AC 03)
        var catalog = await _mediator.Send(
            new GetActiveExercisesByIdsQuery(new[] { workoutExercise.ExerciseId }),
            cancellationToken);

        if (!catalog.TryGetValue(workoutExercise.ExerciseId, out var exercise))
        {
            throw new KeyNotFoundException(
                $"Exercise '{workoutExercise.ExerciseId}' was not found or is inactive in the catalog.");
        }

        SessionExerciseValidator.Validate(
            status,
            completedSets,
            totalReps,
            durationSeconds,
            weightKg,
            exercise.TrackingType);

        // 4. Upsert the performance summary of the scheduled exercise
        await _mediator.Send(
            new RecordSessionExerciseCommand(
                sessionId,
                workoutExerciseId,
                status,
                completedSets,
                totalReps,
                durationSeconds,
                weightKg),
            cancellationToken);

        var recorded = await _mediator.Send(
            new GetSessionExerciseQuery(sessionId, workoutExerciseId),
            cancellationToken);

        if (recorded is null)
        {
            throw new InvalidOperationException("The exercise performance could not be loaded after it was recorded.");
        }

        return recorded;
    }
}
