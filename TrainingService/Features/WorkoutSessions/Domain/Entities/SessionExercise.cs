using TrainingService.Features.WorkoutSessions.Domain.Enums;
using TrainingService.Workout.Entities;

namespace TrainingService.Features.WorkoutSessions.Domain.Entities;

public class SessionExercise
{
    public int Id { get; set; }

    public int SessionId { get; set; }

    public int WorkoutExerciseId { get; set; }

    public SessionExerciseStatus Status { get; set; }

    public int? CompletedSets { get; set; }

    public int? TotalReps { get; set; }

    public int? DurationSeconds { get; set; }

    public decimal? WeightKg { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public WorkoutSession WorkoutSession { get; set; } = null!;

    public WorkoutExercise WorkoutExercise { get; set; } = null!;
}
