using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Features.WorkoutSessions.Domain.Entities;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Features.WorkoutSessions.Queries;

public record SessionExerciseSummaryDto(
    int Id,
    int WorkoutExerciseId,
    SessionExerciseStatus Status,
    int? CompletedSets,
    int? TotalReps,
    int? DurationSeconds,
    decimal? WeightKg,
    DateTime UpdatedAtUtc);

public record ScheduledExerciseSummaryDto(
    int WorkoutExerciseId,
    Guid ExerciseId,
    int OrderIndex,
    int Sets,
    int? Reps,
    int? DurationSeconds,
    int? RestTimeSeconds);

public record WorkoutSessionDetailsDto(
    int Id,
    int UserProgramId,
    int ProgramWorkoutId,
    string Status,
    DateTime StartedAtUtc,
    DateTime? CompletedAtUtc,
    DateTime? CanceledAtUtc,
    Guid? CompletionId,
    IReadOnlyList<SessionExerciseSummaryDto> RecordedExercises,
    IReadOnlyList<ScheduledExerciseSummaryDto> RemainingExercises);

public record GetWorkoutSessionDetailsQuery(Guid UserId, int SessionId)
    : IRequest<WorkoutSessionDetailsDto?>;

// Single generic repository handler: owner scoped projection of a session with its
// recorded exercises and the exercises that are still scheduled (TR-U06)
public sealed class GetWorkoutSessionDetailsQueryHandler
    : IRequestHandler<GetWorkoutSessionDetailsQuery, WorkoutSessionDetailsDto?>
{
    private readonly IGenericRepository<WorkoutSession> _repository;

    public GetWorkoutSessionDetailsQueryHandler(IGenericRepository<WorkoutSession> repository)
    {
        _repository = repository;
    }

    public async Task<WorkoutSessionDetailsDto?> Handle(
        GetWorkoutSessionDetailsQuery request,
        CancellationToken cancellationToken)
    {
        // Direct projection via Select without eager Include overhead
        var projection = await _repository.GetAll()
            .Where(ws => ws.Id == request.SessionId && ws.UserId == request.UserId)
            .Select(ws => new WorkoutSessionDetailsProjection(
                ws.Id,
                ws.UserProgramId,
                ws.ProgramWorkoutId,
                ws.Status,
                ws.StartedAtUtc,
                ws.CompletedAtUtc,
                ws.CanceledAtUtc,
                ws.CompletionId,
                ws.SessionExercises
                    .OrderBy(se => se.WorkoutExerciseId)
                    .Select(se => new SessionExerciseProjection(
                        se.Id,
                        se.WorkoutExerciseId,
                        se.Status,
                        se.CompletedSets,
                        se.TotalReps,
                        se.DurationSeconds,
                        se.WeightKg,
                        se.UpdatedAtUtc))
                    .ToList(),
                ws.ProgramWorkout.Workout.WorkoutExercises
                    .Where(we => !ws.SessionExercises.Any(se => se.WorkoutExerciseId == we.Id))
                    .OrderBy(we => we.OrderIndex)
                    .Select(we => new ScheduledExerciseProjection(
                        we.Id,
                        we.ExerciseId,
                        we.OrderIndex,
                        we.Sets,
                        we.Reps,
                        we.DurationSeconds,
                        we.RestTimeSeconds))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (projection is null)
        {
            return null;
        }

        return new WorkoutSessionDetailsDto(
            projection.Id,
            projection.UserProgramId,
            projection.ProgramWorkoutId,
            projection.Status.ToString(),
            projection.StartedAtUtc,
            projection.CompletedAtUtc,
            projection.CanceledAtUtc,
            projection.CompletionId,
            projection.RecordedExercises
                .Select(e => new SessionExerciseSummaryDto(
                    e.Id,
                    e.WorkoutExerciseId,
                    e.Status,
                    e.CompletedSets,
                    e.TotalReps,
                    e.DurationSeconds,
                    e.WeightKg,
                    e.UpdatedAtUtc))
                .ToList(),
            projection.RemainingExercises
                .Select(e => new ScheduledExerciseSummaryDto(
                    e.WorkoutExerciseId,
                    e.ExerciseId,
                    e.OrderIndex,
                    e.Sets,
                    e.Reps,
                    e.DurationSeconds,
                    e.RestTimeSeconds))
                .ToList());
    }
}

// Projection shapes keep the raw enum values so they can be mapped to strings in memory
public record WorkoutSessionDetailsProjection(
    int Id,
    int UserProgramId,
    int ProgramWorkoutId,
    WorkoutSessionStatus Status,
    DateTime StartedAtUtc,
    DateTime? CompletedAtUtc,
    DateTime? CanceledAtUtc,
    Guid? CompletionId,
    List<SessionExerciseProjection> RecordedExercises,
    List<ScheduledExerciseProjection> RemainingExercises);

public record SessionExerciseProjection(
    int Id,
    int WorkoutExerciseId,
    SessionExerciseStatus Status,
    int? CompletedSets,
    int? TotalReps,
    int? DurationSeconds,
    decimal? WeightKg,
    DateTime UpdatedAtUtc);

public record ScheduledExerciseProjection(
    int WorkoutExerciseId,
    Guid ExerciseId,
    int OrderIndex,
    int Sets,
    int? Reps,
    int? DurationSeconds,
    int? RestTimeSeconds);
