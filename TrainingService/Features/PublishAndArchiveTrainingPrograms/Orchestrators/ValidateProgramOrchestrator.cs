using MediatR;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.DTOs;
using TrainingService.Features.PublishAndArchiveTrainingPrograms.Get;
using TrainingService.Features.TrainingPrograms.Get;
using TrainingService.TrainingProgram.Queries;
using static TrainingService.TrainingProgram.Enums.Enums;

namespace TrainingService.Features.PublishAndArchiveTrainingPrograms.Orchestrators
{
    public class ValidateProgramOrchestrator
    {
        private readonly IMediator _mediator;

        public ValidateProgramOrchestrator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ValidateProgramDTO> Execute(
            int programId,
            CancellationToken cancellationToken)
        {
            var result = new ValidateProgramDTO
            {
                ProgramId = programId
            };

            // 1. Get Program
            var program = await _mediator.Send(
                new GetTrainingProgramByIdQuery(programId),
                cancellationToken);
            // Check if program exists
            if (program == null)
            {
                result.Errors.Add("Program does not exist.");
                return result;
            }

            // 2. Program must be Draft
            if (program.Status != ProgramStatus.Draft)
            {
                result.Errors.Add(
                    "Only Draft programs can be validated for publishing.");

                return result;
            }

            // 3. Required details validation

            if (string.IsNullOrWhiteSpace(program.Goal))
                result.Errors.Add("Goal is required.");

            if (string.IsNullOrWhiteSpace(program.Level))
                result.Errors.Add("Level is required.");

            if (program.DurationWeeks <= 0)
                result.Errors.Add("DurationWeeks must be greater than zero.");

            if (program.DaysPerWeek <= 0)
                result.Errors.Add("DaysPerWeek must be greater than zero.");

            if (string.IsNullOrWhiteSpace(program.Description))
                result.Errors.Add("Description is required.");

            if (!Enum.IsDefined(typeof(AccessTier), program.AccessTier))
                result.Errors.Add("Invalid AccessTier.");

            // Stop if duration or days are invalid
            if (program.DurationWeeks <= 0 || program.DaysPerWeek <= 0)
            {
                result.IsValid = false;
                return result;
            }

            // 4. Get all scheduled slots
            var slots = await _mediator.Send(
                new GetProgramWorkoutsByProgramIdQuery(programId),
                cancellationToken);

            // 5. Expected number of slots
            var expectedSlots =
                program.DurationWeeks * program.DaysPerWeek;

            if (slots.Count != expectedSlots)
            {
                result.Errors.Add(
                    $"Program must contain exactly {expectedSlots} slots. " +
                    $"Current slots: {slots.Count}.");
            }

            // 6. Validate each scheduled slot
            for (int week = 1; week <= program.DurationWeeks; week++)
            {
                for (int day = 1; day <= program.DaysPerWeek; day++)
                {
                    var slotExists = slots.Any(
                        s => s.WeekNumber == week &&
                             s.DayNumber == day);

                    if (!slotExists)
                    {
                        result.Errors.Add(
                            $"Missing Workout at Week {week}, Day {day}.");
                    }
                }
            }

            // 7. Validate Workout references
            foreach (var slot in slots)
            {
                var workout = await _mediator.Send(
                    new GetWorkoutByIdQuery(slot.WorkoutId),
                    cancellationToken);

                if (workout == null)
                {
                    result.Errors.Add(
                        $"Workout {slot.WorkoutId} does not exist.");
                }
            }

            // 8. Final result
            result.IsValid = result.Errors.Count == 0;

            return result;
        }
    }
}
