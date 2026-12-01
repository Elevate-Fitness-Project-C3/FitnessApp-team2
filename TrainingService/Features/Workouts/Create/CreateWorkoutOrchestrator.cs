using MediatR;
using TrainingService.Features.Workouts.Queries;
using TrainingService.Validation;
using TrainingService.Workout.Commands;
using TrainingService.Workout.Validation;

namespace TrainingService.Features.Workouts.Create
{
    public sealed class CreateWorkoutOrchestrator
    {
        private readonly IMediator _mediator;

        public CreateWorkoutOrchestrator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<int> Execute(CreateWorkoutCommand command, CancellationToken cancellationToken = default)
        {
            // 1. Basic format and range validation
            WorkoutValidator.Validate(
                command.Title,
                command.Description,
                command.Difficulty,
                command.EstimatedDurationMinutes,
                command.Exercises);

            // 2. Fetch active exercises from catalog via focused query
            var distinctIds = command.Exercises.Select(e => e.ExerciseId).Distinct().ToList();
            var catalog = await _mediator.Send(new GetActiveExercisesByIdsQuery(distinctIds), cancellationToken);

            if (catalog.Count != distinctIds.Count)
            {
                var missing = distinctIds.Where(id => !catalog.ContainsKey(id)).ToList();
                throw new RequestValidationException(new Dictionary<string, string[]>
                {
                    { "Exercises", [$"The following exercise IDs were not found or are inactive in the catalog: {string.Join(", ", missing)}."] }
                });
            }

            // 3. Validate targets against Exercise TrackingType (Issue 3)
            WorkoutValidator.ValidateTrackingTypes(command.Exercises, catalog);

            // 4. Dispatch creation to handler (single repository)
            return await _mediator.Send(command, cancellationToken);
        }
    }
}
