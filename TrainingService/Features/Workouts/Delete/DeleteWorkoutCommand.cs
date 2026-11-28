using MediatR;
using TrainingService.Repositories.Interfaces;

namespace TrainingService.Workout.Commands
{
    public record DeleteWorkoutCommand(int WorkoutId) : IRequest;

    // Single generic repository handler: manages Workout deletion (cascades to WorkoutExercises)
    public class DeleteWorkoutCommandHandler : IRequestHandler<DeleteWorkoutCommand>
    {
        private readonly IGenericRepository<Entities.Workout> _workoutRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteWorkoutCommandHandler(
            IGenericRepository<Entities.Workout> workoutRepository,
            IUnitOfWork unitOfWork)
        {
            _workoutRepository = workoutRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(DeleteWorkoutCommand request, CancellationToken cancellationToken)
        {
            var workout = await _workoutRepository.GetByIdAsync(request.WorkoutId, cancellationToken);
            if (workout == null)
            {
                throw new KeyNotFoundException($"Workout with ID {request.WorkoutId} was not found.");
            }

            await _unitOfWork.ExecuteAsync(async () =>
            {
                _workoutRepository.Delete(workout);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            });

            return Unit.Value;
        }
    }
}
