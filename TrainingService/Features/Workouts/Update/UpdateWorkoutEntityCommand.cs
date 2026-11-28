using MediatR;
using TrainingService.Repositories.Interfaces;
using TrainingService.Validation;

namespace TrainingService.Workout.Commands
{
    public record UpdateWorkoutEntityCommand(
        int WorkoutId,
        string Title,
        string Description,
        string Difficulty,
        int EstimatedDurationMinutes
    ) : IRequest;

    // Single generic repository handler: manages Workout aggregate root scalar fields
    public class UpdateWorkoutEntityCommandHandler : IRequestHandler<UpdateWorkoutEntityCommand>
    {
        private readonly IGenericRepository<Entities.Workout> _workoutRepository;

        public UpdateWorkoutEntityCommandHandler(IGenericRepository<Entities.Workout> workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        public async Task<Unit> Handle(UpdateWorkoutEntityCommand request, CancellationToken cancellationToken)
        {
            var workout = await _workoutRepository.GetByIdAsync(request.WorkoutId, cancellationToken);
            if (workout == null)
            {
                throw new KeyNotFoundException($"Workout with ID {request.WorkoutId} was not found.");
            }

            var normalizedTitle = request.Title.Trim().ToUpper();
            var titleConflict = await _workoutRepository.AnyAsync(
                w => w.Title.ToUpper() == normalizedTitle && w.Id != request.WorkoutId,
                cancellationToken);

            if (titleConflict)
            {
                throw new RequestValidationException(new Dictionary<string, string[]>
                {
                    { "Title", [$"A workout with the title '{request.Title.Trim()}' already exists in the catalog."] }
                });
            }

            workout.Title = request.Title.Trim();
            workout.Description = request.Description.Trim();
            workout.Difficulty = request.Difficulty.Trim();
            workout.EstimatedDurationMinutes = request.EstimatedDurationMinutes;

            _workoutRepository.Update(workout);
            return Unit.Value;
        }
    }
}
