using TrainingService.Domain.Enums;
using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Validation;

namespace TrainingService.Features.WorkoutSessions.RecordExercise;

public static class SessionExerciseValidator
{
    public static void Validate(
        SessionExerciseStatus status,
        int? completedSets,
        int? totalReps,
        int? durationSeconds,
        decimal? weightKg,
        TrackingType trackingType)
    {
        var errors = new Dictionary<string, string[]>();

        if (!Enum.IsDefined(status))
        {
            throw new RequestValidationException(new Dictionary<string, string[]>
            {
                ["Status"] = ["Invalid exercise performance status."]
            });
        }

        if (status == SessionExerciseStatus.Skipped)
        {
            // AC 03: a skipped exercise does not require any performance metric
            if (completedSets is not null && completedSets.Value < 0)
            {
                errors["CompletedSets"] = ["CompletedSets cannot be negative."];
            }

            if (totalReps is not null && totalReps.Value < 0)
            {
                errors["TotalReps"] = ["TotalReps cannot be negative."];
            }

            if (durationSeconds is not null && durationSeconds.Value < 0)
            {
                errors["DurationSeconds"] = ["DurationSeconds cannot be negative."];
            }

            if (weightKg is not null && weightKg.Value < 0)
            {
                errors["WeightKg"] = ["WeightKg cannot be negative."];
            }

            if (errors.Count > 0)
            {
                throw new RequestValidationException(errors);
            }

            return;
        }

        // AC 03: a performed exercise always reports the completed sets
        if (completedSets is null || completedSets.Value <= 0)
        {
            errors["CompletedSets"] = ["CompletedSets must be greater than zero for a performed exercise."];
        }

        if (totalReps is not null && totalReps.Value <= 0)
        {
            errors["TotalReps"] = ["TotalReps must be greater than zero when reported."];
        }

        if (durationSeconds is not null && durationSeconds.Value <= 0)
        {
            errors["DurationSeconds"] = ["DurationSeconds must be greater than zero when reported."];
        }

        if (weightKg is not null && weightKg.Value < 0)
        {
            errors["WeightKg"] = ["WeightKg cannot be negative."];
        }

        switch (trackingType)
        {
            case TrackingType.RepsOnly:
                if (totalReps is null || totalReps.Value <= 0)
                {
                    errors["TotalReps"] = ["This exercise is tracked by reps only and requires TotalReps greater than zero."];
                }

                if (durationSeconds is not null && durationSeconds.Value > 0)
                {
                    errors["DurationSeconds"] = ["This exercise is tracked by reps only and cannot report DurationSeconds."];
                }
                break;

            case TrackingType.RepsAndWeight:
                if (totalReps is null || totalReps.Value <= 0)
                {
                    errors["TotalReps"] = ["This exercise is tracked by reps and weight and requires TotalReps greater than zero."];
                }

                if (durationSeconds is not null && durationSeconds.Value > 0)
                {
                    errors["DurationSeconds"] = ["This exercise is tracked by reps and weight and cannot report DurationSeconds."];
                }
                break;

            case TrackingType.Duration:
                if (durationSeconds is null || durationSeconds.Value <= 0)
                {
                    errors["DurationSeconds"] = ["This exercise is tracked by duration and requires DurationSeconds greater than zero."];
                }

                if (totalReps is not null && totalReps.Value > 0)
                {
                    errors["TotalReps"] = ["This exercise is tracked by duration and cannot report TotalReps."];
                }
                break;

            case TrackingType.DistanceAndTime:
                if (durationSeconds is null || durationSeconds.Value <= 0)
                {
                    errors["DurationSeconds"] = ["This exercise is tracked by distance and time and requires DurationSeconds greater than zero."];
                }

                if (totalReps is not null && totalReps.Value > 0)
                {
                    errors["TotalReps"] = ["This exercise is tracked by distance and time and cannot report TotalReps."];
                }
                break;
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }
}
