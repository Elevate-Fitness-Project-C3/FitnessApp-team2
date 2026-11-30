using MediatR;
using TrainingService.Features.Workouts.Queries;
using TrainingService.Repositories.Interfaces;
using TrainingService.Validation;
using TrainingService.Workout.Commands;
using TrainingService.Workout.DTOs;
using TrainingService.Workout.Validation;

namespace TrainingService.Features.Workouts.Update
{
    public sealed class UpdateWorkoutOrchestrator
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateWorkoutOrchestrator(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(
            int workoutId,
            string title,
            string description,
            string difficulty,
            int estimatedDurationMinutes,
            List<WorkoutExerciseItem> exercises,
            CancellationToken cancellationToken = default)
        {
            // 1. Basic input validation
            WorkoutValidator.Validate(
                title,
                description,
                difficulty,
                estimatedDurationMinutes,
                exercises);

            // 2. reusable workouts must not alter published programs
            var isLinked = await _mediator.Send(
                new IsWorkoutLinkedToPublishedProgramQuery(workoutId),
                cancellationToken);

            if (isLinked)
            {
                throw new WorkoutPublishedException(
                    $"Workout with ID {workoutId} cannot be modified because it is currently linked to a published training program schedule.");
            }

            // 3. Validate active exercise catalog and TrackingType matching (Issue 3)
            var distinctIds = exercises.Select(e => e.ExerciseId).Distinct().ToList();
            var catalog = await _mediator.Send(
                new GetActiveExercisesByIdsQuery(distinctIds),
                cancellationToken);

            if (catalog.Count != distinctIds.Count)
            {
                var missing = distinctIds.Where(id => !catalog.ContainsKey(id)).ToList();
                throw new RequestValidationException(new Dictionary<string, string[]>
                {
                    { "Exercises", [$"The following exercise IDs were not found or are inactive in the catalog: {string.Join(", ", missing)}."] }
                });
            }

            WorkoutValidator.ValidateTrackingTypes(exercises, catalog);

            // 4. Atomically coordinate updates across single-repository handlers
            await _unitOfWork.ExecuteAsync(async () =>
            {
                await _mediator.Send(
                    new UpdateWorkoutEntityCommand(
                        workoutId,
                        title,
                        description,
                        difficulty,
                        estimatedDurationMinutes),
                    cancellationToken);

                await _mediator.Send(
                    new ReplaceWorkoutExercisesCommand(workoutId, exercises),
                    cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            });
        }
    }
}
