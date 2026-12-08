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
        if (!Enum.IsDefined(status))
        {
            throw new RequestValidationException(new Dictionary<string, string[]>
            {
                ["Status"] = ["Invalid exercise performance status."]
            });
        }

        if (status == SessionExerciseStatus.Skipped)
        {
            if (completedSets.HasValue ||
                totalReps.HasValue ||
                durationSeconds.HasValue ||
                weightKg.HasValue)
            {
                throw new RequestValidationException(new Dictionary<string, string[]>
                {
                    ["Status"] = ["Skipped exercises cannot contain performance metrics."]
                });
            }

            return;
        }

        var errors = new Dictionary<string, string[]>();

        switch (trackingType)
        {
            case TrackingType.RepsOnly:
                RequirePositive(errors, completedSets, "CompletedSets",
                    "This exercise is tracked by reps only and requires CompletedSets greater than zero.");
                RequirePositive(errors, totalReps, "TotalReps",
                    "This exercise is tracked by reps only and requires TotalReps greater than zero.");
                ForbidMetric(errors, durationSeconds.HasValue, "DurationSeconds",
                    "This exercise is tracked by reps only and cannot report DurationSeconds.");
                ForbidMetric(errors, weightKg.HasValue, "WeightKg",
                    "This exercise is tracked by reps only and cannot report WeightKg.");
                break;

            case TrackingType.RepsAndWeight:
                RequirePositive(errors, completedSets, "CompletedSets",
                    "This exercise is tracked by reps and weight and requires CompletedSets greater than zero.");
                RequirePositive(errors, totalReps, "TotalReps",
                    "This exercise is tracked by reps and weight and requires TotalReps greater than zero.");
                RequirePositive(errors, weightKg, "WeightKg",
                    "This exercise is tracked by reps and weight and requires WeightKg greater than zero.");
                ForbidMetric(errors, durationSeconds.HasValue, "DurationSeconds",
                    "This exercise is tracked by reps and weight and cannot report DurationSeconds.");
                break;

            case TrackingType.Duration:
                RequirePositive(errors, durationSeconds, "DurationSeconds",
                    "This exercise is tracked by duration and requires DurationSeconds greater than zero.");
                ForbidMetric(errors, completedSets.HasValue, "CompletedSets",
                    "This exercise is tracked by duration and cannot report CompletedSets.");
                ForbidMetric(errors, totalReps.HasValue, "TotalReps",
                    "This exercise is tracked by duration and cannot report TotalReps.");
                ForbidMetric(errors, weightKg.HasValue, "WeightKg",
                    "This exercise is tracked by duration and cannot report WeightKg.");
                break;

            case TrackingType.DistanceAndTime:
                RequirePositive(errors, durationSeconds, "DurationSeconds",
                    "This exercise is tracked by distance and time and requires DurationSeconds greater than zero.");
                ForbidMetric(errors, completedSets.HasValue, "CompletedSets",
                    "This exercise is tracked by distance and time and cannot report CompletedSets.");
                ForbidMetric(errors, totalReps.HasValue, "TotalReps",
                    "This exercise is tracked by distance and time and cannot report TotalReps.");
                ForbidMetric(errors, weightKg.HasValue, "WeightKg",
                    "This exercise is tracked by distance and time and cannot report WeightKg.");
                break;

            default:
                errors["TrackingType"] = [$"Unsupported exercise tracking type '{trackingType}'."];
                break;
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private static void RequirePositive(
        Dictionary<string, string[]> errors,
        int? value,
        string field,
        string message)
    {
        if (value is null || value.Value <= 0)
        {
            errors[field] = [message];
        }
    }

    private static void RequirePositive(
        Dictionary<string, string[]> errors,
        decimal? value,
        string field,
        string message)
    {
        if (value is null || value.Value <= 0)
        {
            errors[field] = [message];
        }
    }

    private static void ForbidMetric(
        Dictionary<string, string[]> errors,
        bool hasValue,
        string field,
        string message)
    {
        if (hasValue)
        {
            errors[field] = [message];
        }
    }
}
