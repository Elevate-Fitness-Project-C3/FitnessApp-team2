using MediatR;
using TrainingService.Features.Workouts.Queries;
using TrainingService.Workout.Commands;

namespace TrainingService.Features.Workouts.Delete
{
    public sealed class DeleteWorkoutOrchestrator
    {
        private readonly IMediator _mediator;

        public DeleteWorkoutOrchestrator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Execute(int workoutId, CancellationToken cancellationToken = default)
        {
            // 1. Cannot delete workout used in published programs
            var isLinked = await _mediator.Send(
                new IsWorkoutLinkedToPublishedProgramQuery(workoutId),
                cancellationToken);

            if (isLinked)
            {
                throw new WorkoutPublishedException(
                    $"Workout with ID {workoutId} cannot be deleted because it is part of a published training program schedule.");
            }

            // 2. Dispatch delete to single-repository handler
            await _mediator.Send(new DeleteWorkoutCommand(workoutId), cancellationToken);
        }
    }
}
