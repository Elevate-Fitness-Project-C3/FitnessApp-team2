using MediatR;
using Microsoft.EntityFrameworkCore;
using TrainingService.Repositories.Interfaces;
using TrainingService.Workout.DTOs;
using TrainingService.Workout.Entities;

namespace TrainingService.Workout.Commands
{
    public record ReplaceWorkoutExercisesCommand(
        int WorkoutId,
        List<WorkoutExerciseItem> Exercises
    ) : IRequest;

    // Single generic repository handler: manages WorkoutExercise entries
    public class ReplaceWorkoutExercisesCommandHandler : IRequestHandler<ReplaceWorkoutExercisesCommand>
    {
        private readonly IGenericRepository<WorkoutExercise> _workoutExerciseRepository;

        public ReplaceWorkoutExercisesCommandHandler(
            IGenericRepository<WorkoutExercise> workoutExerciseRepository)
        {
            _workoutExerciseRepository = workoutExerciseRepository;
        }

        public async Task<Unit> Handle(ReplaceWorkoutExercisesCommand request, CancellationToken cancellationToken)
        {
            var existingExercises = await _workoutExerciseRepository.GetAll(tracking: true)
                .Where(we => we.WorkoutId == request.WorkoutId)
                .ToListAsync(cancellationToken);

            foreach (var ex in existingExercises)
            {
                _workoutExerciseRepository.Delete(ex);
            }

            foreach (var item in request.Exercises.OrderBy(e => e.OrderIndex))
            {
                _workoutExerciseRepository.Add(new WorkoutExercise
                {
                    WorkoutId = request.WorkoutId,
                    ExerciseId = item.ExerciseId,
                    OrderIndex = item.OrderIndex,
                    Sets = item.Sets,
                    Reps = item.Reps,
                    DurationSeconds = item.DurationSeconds,
                    RestTimeSeconds = item.RestTimeSeconds
                });
            }

            return Unit.Value;
        }
    }
}
