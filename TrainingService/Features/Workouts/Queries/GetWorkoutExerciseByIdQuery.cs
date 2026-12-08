using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Repositories.Interfaces;
using TrainingService.Workout.Entities;

namespace TrainingService.Features.Workouts.Queries;

public record WorkoutExerciseSummaryDto(
    int Id,
    int WorkoutId,
    Guid ExerciseId,
    int OrderIndex,
    int Sets,
    int? Reps,
    int? DurationSeconds,
    int? RestTimeSeconds);

public record GetWorkoutExerciseByIdQuery(int WorkoutExerciseId)
    : IRequest<WorkoutExerciseSummaryDto?>;

// Single generic repository handler: reads a scheduled exercise entry of a workout
public sealed class GetWorkoutExerciseByIdQueryHandler
    : IRequestHandler<GetWorkoutExerciseByIdQuery, WorkoutExerciseSummaryDto?>
{
    private readonly IGenericRepository<WorkoutExercise> _repository;

    public GetWorkoutExerciseByIdQueryHandler(IGenericRepository<WorkoutExercise> repository)
    {
        _repository = repository;
    }

    public async Task<WorkoutExerciseSummaryDto?> Handle(
        GetWorkoutExerciseByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAll()
            .Where(we => we.Id == request.WorkoutExerciseId)
            .Select(we => new WorkoutExerciseSummaryDto(
                we.Id,
                we.WorkoutId,
                we.ExerciseId,
                we.OrderIndex,
                we.Sets,
                we.Reps,
                we.DurationSeconds,
                we.RestTimeSeconds))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
